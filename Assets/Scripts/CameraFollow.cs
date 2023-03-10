using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
	GameObject player;

	public Vector3 offset;
	public static Vector3 desiredPos;
	public static Vector3 smoothedPos;

	// Use this for initialization
	void Start()
	{
        player = GameObject.FindWithTag("player");
	}

	// Update is called once per frame
	void FixedUpdate()
	{
		if (player != null)
		{
			Vector3 camPos = transform.position;
			desiredPos = player.transform.position;

			smoothedPos = Vector3.Lerp(camPos, desiredPos, 0.125f);

			transform.position = new Vector3(smoothedPos.x, smoothedPos.y, transform.position.z);
		}
	}
}