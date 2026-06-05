using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Hanoika {

/// <summary>
/// Класс описывает башню из дисков.
/// </summary>
public class Tower : MonoBehaviour, IPointerClickHandler {

	public int TowerIndex = 1;
	public int Count;
	public Disk DiskPrefab;
	public Display MainDisplay;
	public Image SelectionHighlight;

	private GameObject Stick;
	private Stack<Disk> Disks;
	private float TowerHeight, DiskMaxWidth, DiskMinWidth, DiskMaxHeight, Hstep, Wstep;

	void Start () {
		Disks = new Stack<Disk> ();
		Stick = gameObject;
		TowerHeight = Stick.GetComponent<RectTransform> ().rect.height;
		DiskMaxHeight = DiskPrefab.GetComponent<RectTransform> ().rect.height;
		DiskMaxWidth = DiskPrefab.GetComponent<RectTransform> ().rect.width;
		DiskMinWidth = DiskMaxWidth / 3;
		if (SelectionHighlight != null)
			SelectionHighlight.gameObject.SetActive (false);
	}

	public void OnPointerClick (PointerEventData eventData) {
		MainDisplay.OnTowerClicked (TowerIndex);
	}

/// <summary>
/// Очистить башню, удалив физически из нее все диски.
/// </summary>
	public void ClearTower () {
		while (Count > 0) {
			Disk temp = RemoveDisk ();
			if (temp != null)
				Destroy (temp.gameObject);
		}
		SetSelected (false);
	}

/// <summary>
/// Создает башню из заданного кол-ва дисков.
/// </summary>
	public void CreateInitialTower (int k) {
		for (int i = 1; i <= k; i++) {
			Disk temp = Instantiate (DiskPrefab);
			temp.name += i.ToString ();
			temp.SetSize (k - i + 1);
			temp.GetComponent<Image> ().color = Random.ColorHSV ();
			PlaceDiskImmediate (temp);
		}
	}

	public void SetTower (int k) {
		if (TowerHeight / k < DiskMaxHeight)
			Hstep = TowerHeight / k;
		else
			Hstep = DiskMaxHeight;
		Wstep = (DiskMaxWidth - DiskMinWidth) / k;
	}

	public Disk PeekDisk () {
		if (Disks.Count == 0)
			return null;
		return Disks.Peek ();
	}

	public void SetSelected (bool selected) {
		if (SelectionHighlight != null)
			SelectionHighlight.gameObject.SetActive (selected);
	}

	private void AddDisk (Disk disk) {
		Disks.Push (disk);
		Count = Disks.Count;
	}

	public Disk RemoveDisk () {
		Disk d = Disks.Pop ();
		Count = Disks.Count;
		return d;
	}

/// <summary>
/// Размещает диск без анимации (начальная расстановка).
/// </summary>
	public void PlaceDiskImmediate (Disk disk) {
		Vector2 target = PrepareDiskPlacement (disk);
		disk.transform.position = new Vector3 (target.x, target.y, 0);
	}

/// <summary>
/// Подготавливает диск в башне и возвращает целевые координаты для анимации.
/// </summary>
	public Vector2 PrepareDiskPlacement (Disk disk) {
		int k = Count;
		AddDisk (disk);

		float width = DiskMaxWidth - k * Wstep;
		float height = Hstep;
		disk.Set (MainDisplay, Stick, width, height);

		float x = Stick.transform.position.x;
		float y = Stick.transform.position.y + k * Hstep - TowerHeight / 2;
		return new Vector2 (x, y);
	}

}
}
