/*
 * Copyright (c) 2026 Vasilije Bursać. All rights reserved.
 *
 * Project: Mobile VR demo with Google Cardboard SDK
 * Course:  Virtual Reality Systems
 *          Faculty of Technical Sciences, University of Novi Sad
 *
 * This file is original code written by the author as teaching
 * material for the course above.
 *
 * Students enrolled in the course may use, modify and extend this
 * code for learning purposes and for completing their academic
 * assignments and projects. This notice must be retained in all
 * copies and modified versions.
 *
 * Republishing or redistributing this code, in original or modified
 * form, as standalone educational material, tutorials or teaching
 * resources is not permitted without prior explicit written
 * permission from the author. Presenting the original implementation
 * as one's own work is not permitted.
 *
 * Third-party components (e.g. the Google Cardboard SDK) are not
 * covered by this notice and remain subject to their respective
 * authorship, copyright and licensing terms.
 * 
 * For permission requests or to report misuse, contact:
 * vasilijebursac@uns.ac.rs
 */

using Google.XR.Cardboard;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Lets the user choose a key or controller button as the "action button", saves that choice
// between sessions, and recenters the view when the button is pressed.
public class InputManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // NOTE:
        // RegisterActionButton() and ReadInput() are called together here
        // only as an example to demonstrate the full input-binding workflow.
        //
        // In a real application, these would typically NOT be executed
        // in the same update loop (e.g., binding in a settings menu and/or on first application start,
        // and input reading during normal gameplay).


        // Listens for user input to (re)bind an action to a specific key
        // and stores that binding persistently between sessions.
        RegisterActionButton();

        // Checks whether the previously registered input was performed
        // and triggers the corresponding action if detected.
        ReadInput();
    }

    private static void ReadInput()
    {
        if (Input.GetKeyDown((KeyCode)PlayerPrefs.GetInt("Action Button")))
        {
            Debug.Log("Action Performed");
            Api.Recenter();
        }
    }

    private static void RegisterActionButton()
    {
        if (Input.anyKeyDown)
        {
            foreach (KeyCode keyCode in System.Enum.GetValues(typeof(KeyCode)))
            {
                if (Input.GetKeyDown(keyCode))
                {
                    Debug.Log(keyCode);
                    PlayerPrefs.SetInt("Action Button", (int)keyCode);
                }
            }
        }
    }
}
