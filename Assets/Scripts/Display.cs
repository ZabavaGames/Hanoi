using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Hanoika {

/// <summary>
/// Класс обрабатывает вывод на экран.
/// </summary>
public class Display : MonoBehaviour {

	public Text Count, Input, Error, Status;
	public Button Play, Enter;
	public Image Success;
	public Control Main;

	public const float TimeToFly = 0.5f;

	private int MovesCount;
	private bool IsAnimating;

	void Start () {
		Success.gameObject.SetActive (false);
		Play.gameObject.SetActive (false);
		if (Error != null)
			Error.gameObject.SetActive (false);
		if (Status != null)
			Status.text = "Введите число дисков и нажмите Enter";
	}

/// <summary>
/// Считываем число из поля ввода и запускаем процесс генерации пирамиды.
/// </summary>
	public void OnEnterButtonPressed () {
		ClearError ();
		Success.gameObject.SetActive (false);

		string s = Input.text.Trim ();
		if (s == String.Empty) {
			ShowError ("Введите число дисков");
			return;
		}

		if (!int.TryParse (s, out int k)) {
			ShowError ("Введите целое число");
			return;
		}

		if (k <= 0) {
			ShowError ("Число дисков должно быть больше 0");
			return;
		}

		if (k >= Solution.MaxSolutionDifficulty) {
			ShowError ("Максимум " + (Solution.MaxSolutionDifficulty - 1) + " дисков");
			return;
		}

		Play.gameObject.SetActive (false);
		Enter.gameObject.SetActive (false);
		Main.Init (k);
		MovesCount = 0;
		Count.text = MovesCount.ToString ();
		Input.text = String.Empty;
		if (Status != null)
			Status.text = "Кликните башни для ручной игры или нажмите Play";
		StartCoroutine (StartGame ());
	}

	private IEnumerator StartGame () {
		while (IsAnimating)
			yield return null;
		Play.gameObject.SetActive (true);
		Enter.gameObject.SetActive (true);
	}

/// <summary>
/// Запускаем автоматическое решение головоломки.
/// </summary>
	public void OnPlayButtonPressed () {
		Play.gameObject.SetActive (false);
		Enter.gameObject.SetActive (false);
		Success.gameObject.SetActive (false);
		ClearError ();
		MovesCount = 0;
		Count.text = MovesCount.ToString ();
		if (Status != null)
			Status.text = "Автоматическое решение...";
		StartCoroutine (AutoPlayCoroutine ());
	}

	private IEnumerator AutoPlayCoroutine () {
		yield return Main.PlayCoroutine ();
		ShowSuccess ();
		if (Status != null)
			Status.text = "Головоломка решена!";
		Enter.gameObject.SetActive (true);
	}

/// <summary>
/// Обработка клика по башне (ручной режим).
/// </summary>
	public void OnTowerClicked (int towerIndex) {
		Main.OnTowerClicked (towerIndex);
	}

/// <summary>
/// Поместить диск в указанную башню с анимацией.
/// </summary>
	public IEnumerator PlaceDiskOnStickCoroutine (Disk disk, Tower t) {
		Vector2 target = t.PrepareDiskPlacement (disk);
		yield return MoveObjectCoroutine (disk.gameObject, target.x, target.y);
		MovesCount++;
		Count.text = MovesCount.ToString ();
	}

/// <summary>
/// Переместить объект на экране с ожиданием завершения анимации.
/// </summary>
	public IEnumerator MoveObjectCoroutine (GameObject obj, float x, float y) {
		while (IsAnimating)
			yield return null;
		yield return FlyTo (obj, x, y);
	}

	private IEnumerator FlyTo (GameObject obj, float x, float y) {
		IsAnimating = true;

		float curtime = 0;
		Vector3 newpos = new Vector3 (x, y, 0);
		Vector3 oldpos = obj.transform.position;
		while (curtime <= TimeToFly) {
			obj.transform.position = Vector3.Lerp (oldpos, newpos, curtime / TimeToFly);
			curtime += Time.deltaTime;
			yield return null;
		}
		obj.transform.position = newpos;

		IsAnimating = false;
	}

	public void ShowError (string message) {
		if (Error != null) {
			Error.text = message;
			Error.gameObject.SetActive (true);
		} else {
			Debug.LogWarning (message);
		}
	}

	public void ClearError () {
		if (Error != null)
			Error.gameObject.SetActive (false);
	}

	public void ShowSuccess () {
		Success.gameObject.SetActive (true);
	}

}
}
