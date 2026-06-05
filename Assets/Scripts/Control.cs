using System.Collections;
using UnityEngine;

namespace Hanoika {

/// <summary>
/// Класс, управляющий башнями и решением.
/// </summary>
public class Control : MonoBehaviour {

	public Tower Tower1, Tower2, Tower3;
	public Display MainDisplay;
	public Solution TaskSolution;

	private Tower[] Towers;
	private int NumberOfDisks;
	private int? SelectedTower;
	private bool IsAutoSolving;

	void Start () {
		Towers = new Tower[] { Tower1, Tower2, Tower3 };
		for (int i = 0; i < Towers.Length; i++)
			Towers[i].TowerIndex = i + 1;
	}

/// <summary>
/// Инициализация головоломки с заданным кол-вом дисков.
/// </summary>
	public void Init (int k) {
		ClearAllTowers ();
		ClearSelection ();
		NumberOfDisks = k;
		foreach (Tower t in Towers)
			t.SetTower (k);
		Towers[0].CreateInitialTower (k);
	}

	private void ClearAllTowers () {
		foreach (Tower t in Towers)
			t.ClearTower ();
	}

/// <summary>
/// Запуск автоматического решения с ожиданием анимаций.
/// </summary>
	public IEnumerator PlayCoroutine () {
		if (NumberOfDisks <= 0 || NumberOfDisks >= Solution.MaxSolutionDifficulty)
			yield break;

		IsAutoSolving = true;
		ClearSelection ();
		yield return TaskSolution.Solve (NumberOfDisks);
		IsAutoSolving = false;
	}

/// <summary>
/// Перемещает диск из одной башни в другую с анимацией.
/// </summary>
	public IEnumerator MoveDiskFromToCoroutine (int one, int two) {
		Tower towerFrom = Towers[one - 1];
		Tower towerTo = Towers[two - 1];

		if (towerFrom.Count > 0) {
			Disk disk = towerFrom.RemoveDisk ();
			if (disk != null)
				yield return MainDisplay.PlaceDiskOnStickCoroutine (disk, towerTo);
		}
	}

/// <summary>
/// Обработка клика по башне в ручном режиме.
/// </summary>
	public void OnTowerClicked (int towerIndex) {
		if (IsAutoSolving || NumberOfDisks <= 0)
			return;

		if (!SelectedTower.HasValue) {
			if (Towers[towerIndex - 1].Count > 0) {
				SelectedTower = towerIndex;
				Towers[towerIndex - 1].SetSelected (true);
			}
			return;
		}

		int from = SelectedTower.Value;
		ClearSelection ();

		if (from == towerIndex)
			return;

		if (!CanMove (from, towerIndex)) {
			MainDisplay.ShowError ("Нельзя положить больший диск на меньший");
			return;
		}

		StartCoroutine (ManualMoveCoroutine (from, towerIndex));
	}

	private IEnumerator ManualMoveCoroutine (int from, int to) {
		yield return MoveDiskFromToCoroutine (from, to);
		if (IsSolved ())
			MainDisplay.ShowSuccess ();
	}

	public bool CanMove (int from, int to) {
		if (from == to)
			return false;

		Tower towerFrom = Towers[from - 1];
		Tower towerTo = Towers[to - 1];
		if (towerFrom.Count == 0)
			return false;

		Disk moving = towerFrom.PeekDisk ();
		if (towerTo.Count == 0)
			return true;

		return moving.Size < towerTo.PeekDisk ().Size;
	}

	public bool IsSolved () {
		return Towers[2].Count == NumberOfDisks;
	}

	private void ClearSelection () {
		if (SelectedTower.HasValue) {
			Towers[SelectedTower.Value - 1].SetSelected (false);
			SelectedTower = null;
		}
	}

}
}
