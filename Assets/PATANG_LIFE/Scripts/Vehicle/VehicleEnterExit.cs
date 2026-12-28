using UnityEngine;
using PatangLife.Player;

namespace PatangLife.Vehicle
{
    /// <summary>
    /// Toggles between on-foot control and a car seat. Assign a nearby exit point
    /// and a seat anchor; wire EnterOrExit from the interaction button.
    /// </summary>
    public sealed class VehicleEnterExit : MonoBehaviour
    {
        [SerializeField] private PlayerMotor playerMotor;
        [SerializeField] private CharacterController playerCollider;
        [SerializeField] private Transform seatAnchor;
        [SerializeField] private Transform exitPoint;
        [SerializeField] private CarDriveController carDrive;
        [SerializeField] private GameObject onFootControls;
        [SerializeField] private GameObject drivingControls;

        public bool IsPlayerInside { get; private set; }

        public void EnterOrExit()
        {
            if (IsPlayerInside) ExitVehicle();
            else EnterVehicle();
        }

        public void EnterVehicle()
        {
            if (IsPlayerInside || playerMotor == null || seatAnchor == null) return;

            if (carDrive != null) carDrive.StopControls();
            playerMotor.SetMoveInput(Vector2.zero);
            playerMotor.SetLookInput(Vector2.zero);
            playerMotor.enabled = false;
            if (playerCollider != null) playerCollider.enabled = false;

            Transform playerTransform = playerMotor.transform;
            playerTransform.SetParent(seatAnchor, false);
            playerTransform.localPosition = Vector3.zero;
            playerTransform.localRotation = Quaternion.identity;

            IsPlayerInside = true;
            if (onFootControls != null) onFootControls.SetActive(false);
            if (drivingControls != null) drivingControls.SetActive(true);
        }

        public void ExitVehicle()
        {
            if (!IsPlayerInside || playerMotor == null) return;

            if (carDrive != null) carDrive.StopControls();
            Transform playerTransform = playerMotor.transform;
            playerTransform.SetParent(null, true);
            if (exitPoint != null)
            {
                playerTransform.SetPositionAndRotation(exitPoint.position, exitPoint.rotation);
            }

            if (playerCollider != null) playerCollider.enabled = true;
            playerMotor.enabled = true;
            IsPlayerInside = false;
            if (drivingControls != null) drivingControls.SetActive(false);
            if (onFootControls != null) onFootControls.SetActive(true);
        }
    }
}