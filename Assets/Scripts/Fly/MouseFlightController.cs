//
// Copyright (c) Brian Hernandez. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for details.
//

using UnityEngine;

namespace MFlight
{
    /// <summary>
    /// Version simplificada - SOLO calcula posiciones del HUD
    /// NO mueve la camara, NO sigue al jugador
    /// </summary>
    public class MouseFlightController : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] [Tooltip("Transform of the aircraft")]
        private Transform aircraft = null;

        [Header("Options")]
        [SerializeField] [Tooltip("How far the boresight is from the aircraft")]
        private float aimDistance = 500f;

        /// <summary>
        /// Punto frente a la nave (boresight)
        /// </summary>
        public Vector3 BoresightPos
        {
            get
            {
                if (aircraft == null)
                    return transform.forward * aimDistance;
                
                return aircraft.position + (aircraft.forward * aimDistance);
            }
        }

        /// <summary>
        /// Posicion del mouse (mismo punto que boresight para mantenerlo estatico)
        /// </summary>
        public Vector3 MouseAimPos
        {
            get { return BoresightPos; }
        }

        private void Awake()
        {
            if (aircraft == null)
                Debug.LogError(name + " - No aircraft transform assigned!");
            
            // IMPORTANTE: NO parentear nada, NO mover la camara
            // Este script solo calcula posiciones
        }
    }
}