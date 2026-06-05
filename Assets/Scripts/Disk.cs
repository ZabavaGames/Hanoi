using System.Collections;
using UnityEngine;

namespace Hanoika {

/// <summary>
/// Класс диска.
/// </summary>
public class Disk : MonoBehaviour {

	public int Size { get; private set; }
	private Display MainDisplay;

	public void SetSize (int size) {
		Size = size;
	}

/// <summary>
/// Set the specified parent, width and height.
/// </summary>
	public void Set (Display display, GameObject parent, float width, float height) {
		MainDisplay = display;
		transform.SetParent (parent.transform, true);
		RectTransform rt = GetComponent<RectTransform> ();
		if (rt != null)
			rt.sizeDelta = new Vector2 (width, height);
	}

/// <summary>
/// Move to the specified x and y with animation.
/// </summary>
	public IEnumerator MoveToCoroutine (float x, float y) {
		yield return MainDisplay.MoveObjectCoroutine (gameObject, x, y);
	}

}
}
