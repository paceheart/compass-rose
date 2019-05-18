using UnityEngine;
using System.Collections;

/// <summary>
/// basic script to move the player
/// </summary>
public class Player : MonoBehaviour {

	/// <summary>
	/// player speed
	/// </summary>
	public float m_Speed = 5.0f;
	/// <summary>
	/// reference to Rigidbody
	/// </summary>
	private Rigidbody m_Controller;

	/// <summary>
	/// get reference to Rigidbody
	/// </summary>
	void Start () {
		m_Controller = GetComponent<Rigidbody>();
	}
	
	/// <summary>
	/// move player using Input Axis and Rigidbody
	/// </summary>
	void Update () {
		Vector3 movement = new Vector3(Input.GetAxis("Horizontal"),Input.GetAxis("Vertical"));
		m_Controller.MovePosition(transform.position + (movement * m_Speed * Time.deltaTime));
	}
}
