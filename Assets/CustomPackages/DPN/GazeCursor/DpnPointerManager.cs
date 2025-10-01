/************************************************************************************

Copyright   :   Copyright 2015-2017 DeePoon LLC. All Rights reserved.

DPVR Developer Website: http://developer.dpvr.cn

************************************************************************************/

using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace dpn
{
    public class DpnPointerManager : MonoBehaviour
    {
        [SerializeField]
        public DpnBasePointer pointer;

        [SerializeField]
        public DpnBaseRay ray;

        private static DpnPointerManager instance;

        public static DpnPointerManager Instance
        {
            get
            {
                if (instance == null)
                    instance = FindObjectOfType<DpnPointerManager>();
                return instance;
            }
        }

        private void OnDestroy()
        {
            instance = null;
        }

        private void Awake()
        {
            IsRaycastEnabled = true;
        }

        private void OnEnable()
        {
            DpnCameraRig.onPeripheralChanged += OnPeripheralChanged;
            DpnCameraRig.onRecenter += OnRencenter;
        }

        private void OnDisable()
        {
            DpnCameraRig.onPeripheralChanged -= OnPeripheralChanged;
            DpnCameraRig.onRecenter -= OnRencenter;
        }

        private IEnumerator Start()
        {
            yield return new WaitForSeconds(1);
            foreach (Transform child in this.gameObject.transform)
                child.gameObject.layer = 31;
            this.gameObject.layer = 31;
        }

        private IEnumerator _SetRaycastEnable()
        {
            yield return new WaitForEndOfFrame();
            pointer.gameObject.SetActive(true);
            ray.gameObject.SetActive(true);
        }

        /// <summary>
        ///
        /// </summary>
        public bool IsRaycastEnabled
        {
            get; set;
        }

        private GameObject _lastGameObejct = null;

        private void OnNoInteraction(Ray castRay, Quaternion pointerRotation)
        {
            float z = (DpnCameraRig._instance._center_eye.nearClipPlane + DpnCameraRig._instance._center_eye.farClipPlane) * 0.5f;
            Vector3 worldPos = castRay.origin + castRay.direction * z;

            SetPointerMatrix(worldPos, pointerRotation);

            if (_lastGameObejct != null)
            {
                _lastGameObejct = null;
                pointer.transform.localScale = Vector3.one;
                pointer.OnExitObject(_lastGameObejct);
            }
        }

        public void ProcessMove(PointerEventData pointerEvent)
        {
            if (!DpnManager.DPVRPointer || DpnCameraRig._instance == null)
                return;

            GameObject castObject = pointerEvent.pointerCurrentRaycast.gameObject;

            Ray castRay = DpnCameraRig._instance.CurrentPeripheral.GetRay();
            // Transform rayOrig = DpnCameraRig._instance.CurrentPeripheral.RayOrig;

            Quaternion pointerRotation = Quaternion.LookRotation(castRay.direction);

            if (castObject && IsRaycastEnabled)
            {
                BaseRaycaster raycaster = pointerEvent.pointerCurrentRaycast.module;
                Ray intersectionRay = new Ray();
                if (raycaster != null)
                {
                    intersectionRay = castRay;
                }
                else if (pointerEvent.enterEventCamera != null)
                {
                    Camera cam = pointerEvent.enterEventCamera;
                    intersectionRay = new Ray(cam.transform.position, cam.transform.forward);
                }

                Vector3 intersectionPos = pointerEvent.pointerCurrentRaycast.worldPosition;
                if (intersectionPos == Vector3.zero)
                {
                    Camera camera = pointerEvent.enterEventCamera;
                    if (camera != null)
                    {
                        float intersectionDistance = pointerEvent.pointerCurrentRaycast.distance + camera.nearClipPlane;
                        intersectionPos = camera.transform.position + intersectionRay.direction * intersectionDistance;
                    }
                }

                SetPointerMatrix(intersectionPos, pointerRotation);

                if (_lastGameObejct == null || _lastGameObejct != castObject)
                {
                    _lastGameObejct = castObject;

                    pointer.OnEnterObject(_lastGameObejct);
                    pointer.transform.localScale = Vector3.zero;
                }
                else
                {
                    pointer.transform.localScale = Vector3.one;
                    pointer.OnHoverObject(_lastGameObejct);
                }
            }
            else
            {
                OnNoInteraction(castRay, pointerRotation);
            }
        }

        private void SetPointerMatrix(Vector3 position, Quaternion rotaion)
        {
            if (pointer == null)
                return;

            if (DpnUICamera.instance != null && pointer.gameObject.layer == LayerMask.NameToLayer("UI"))
            {
                pointer.transform.position = new Vector3(0, 0, (position - DpnCameraRig.Instance.transform.position).magnitude);
                pointer.transform.rotation = Quaternion.identity;
            }
            else
            {
                pointer.transform.position = position;
                pointer.transform.rotation = rotaion;
            }
        }

        private void LateUpdate()
        {
            if (DpnCameraRig._instance.CurrentPeripheral == null)
                return;
            if (DpnStandaloneInputModule.Instance == null)
            {
                Ray castRay = DpnCameraRig._instance.CurrentPeripheral.GetRay();
                Quaternion pointerRotation = Quaternion.LookRotation(castRay.direction);
                OnNoInteraction(castRay, pointerRotation);
            }

            Ray r = DpnCameraRig._instance.CurrentPeripheral.GetRay();
            ray.Set(r.origin, pointer.transform.position);
        }

        private IEnumerator _SetRayVisible()
        {
            yield return new WaitForEndOfFrame();
            ray.SetVisible(DpnCameraRig._instance.CurrentPeripheral.PeripheralType != DPVRPeripheral.None);
        }

        private void OnPeripheralChanged(DpnBasePeripheral peripheral)
        {
            StartCoroutine(_SetRayVisible());
        }

        private void OnRencenter()
        {
            pointer.SetVisible(false);
            ray.SetVisible(false);

            StartCoroutine(_OnRecenter());
        }

        private IEnumerator _OnRecenter()
        {
            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();
            pointer.SetVisible(true);
            ray.SetVisible(true);
        }

        private bool isPointerEnabled = true;

        public bool IsPointerEnabled
        {
            get
            {
                return isPointerEnabled;
            }
            set
            {
                pointer.gameObject.SetActive(value);
                isPointerEnabled = value;
            }
        }

        private bool isRayEnabled = true;

        public bool IsRayEnabled
        {
            get
            {
                return IsRayEnabled;
            }
            set
            {
                ray.gameObject.SetActive(value);
                isRayEnabled = value;
            }
        }
    }
}