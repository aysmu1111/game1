using UnityEngine;
using UnityEngine.UI;

public class SensitivitySlider : MonoBehaviour
{
	private void Start()
	{
		GetComponent<Slider>().value = PlayerPrefs.GetFloat("MouseSensitivity", 0.5f);
	}
}
