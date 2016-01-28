using UnityEngine;
using System.Collections;

public class CameraMovement : MonoBehaviour
{
	public Transform target;
	public float distance = 20f;
	public float height = 7f;
	public float rotationDamping = 2f;
	public float pivotDamping = 2f;
	public float fastPivotDampingMultiplyer = 5f;
	public float maxPositionDiff = 7f;
	public float lookAtDistance = 1000f;
	public float barierTimeout = 0.2f;

	private float hitTime = 0;

	void LateUpdate ()
	{
		if (!target)
		{
			return;
		}



		Vector3 currentUp = Quaternion.Lerp(Quaternion.identity, Quaternion.FromToRotation(transform.up, target.up), rotationDamping * Time.deltaTime) * transform.up;
		float rotationDiff = Vector3.Angle(currentUp, target.up);

		transform.LookAt(target.position + target.forward * lookAtDistance, currentUp);

		float currentHeight = Mathf.Lerp(height, 0, Mathf.Min(1, rotationDiff / 90f));
		Vector3 pivot = target.up * currentHeight - target.forward * distance;
		Vector3 wantedPosition = target.position + pivot;
		Vector3 currentPosition = transform.position;


		RaycastHit hitInfo=new RaycastHit();
		Vector3 pivotDirection = pivot.normalized;
		float positionSpeed = pivotDamping;
		bool gotHit = Physics.Raycast(target.position, pivotDirection, out hitInfo, pivot.magnitude);

		if (gotHit)
		{
			hitTime += Time.deltaTime;
		}
		else
		{
			hitTime = 0;
		}

		if (hitTime > barierTimeout)
		{
			wantedPosition = target.position + pivotDirection * hitInfo.distance;
			positionSpeed *= fastPivotDampingMultiplyer;
			currentPosition = Vector3.Lerp(currentPosition, wantedPosition, positionSpeed * Time.deltaTime);
		}
		else
		{
			Vector3 positionDiff = (wantedPosition - currentPosition);

			if (maxPositionDiff > 0 && (positionDiff.magnitude - maxPositionDiff) > maxPositionDiff * 0.01)
			{
				currentPosition = Vector3.Lerp(wantedPosition, currentPosition, maxPositionDiff / positionDiff.magnitude);
			}
			else
			{
				currentPosition = Vector3.Lerp(currentPosition, wantedPosition, positionSpeed * Time.deltaTime);
			}
		}
		transform.position = currentPosition;
	}
}
