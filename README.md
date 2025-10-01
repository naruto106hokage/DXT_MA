DXT Master App (DXT_MA) - Birr Educational Platform Hub
Overview
The DXT Master App is the central client application developed in Unity for the Birr Educational Platform. It serves as the primary gateway for users to access and navigate between several independent educational modules focused on Augmented and Virtual Reality (AR/VR) content.

This repository represents the core framework responsible for a stable user experience, module loading, and smooth transitions within the VR/AR environment.

Key Contributions & Features
Central Module Hub: Provides a single, clean user interface (UI) for accessing all integrated educational modules.

Module Management: Designed to efficiently load and unload five distinct educational AR/VR modules (e.g., Taj Mahal, Photosynthesis, Graph Whole Numbers) to manage memory and performance.

VR/AR Navigation: Implements robust scene and data persistence logic to transition users efficiently between the main menu and specialized AR/VR module scenes.

Unity Development: Built using C# within the Unity engine, focusing on stability and high performance critical for AR/VR deployment.

Technologies Used
Platform: Unity Engine (C#)

Focus: AR/VR SDKs (implementation details in individual modules), Scene Management, UI/UX Design

Setup Instructions
Clone the Repository:

git clone [https://github.com/naruto106hokage/DXT_MA.git](https://github.com/naruto106hokage/DXT_MA.git)

Open in Unity: Open the cloned folder using your preferred Unity Editor version (recommended 2022.3+).

Module Dependency: This repository only contains the master app's logic. Ensure the specific educational module packages (e.g., Taj Mahal, Photosynthesis) are correctly imported and referenced within the Assets folder structure, as the master app relies on these external assets for its content.

Build: Configure build settings for the target AR/VR device (e.g., Android, Meta Quest) and build the application.
