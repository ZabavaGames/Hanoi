using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Hanoika {

/// <summary>
/// Класс реализует решение головоломки (визуальный и отладочный режимы).
/// </summary>
public class Solution : MonoBehaviour {

	public const int MaxSolutionDifficulty = 64;
	public Control Main;

	[SerializeField]
	private bool debugMode;

/// <summary>
/// Запуск визуального решения с ожиданием анимаций.
/// </summary>
	public IEnumerator Solve (int k) {
		if (debugMode) {
			RunDebug (k);
			yield break;
		}
		yield return RecursiveSolutionCoroutine (k, 1, 2, 3);
	}

/// <summary>
/// Отладочное решение на стеках с выводом в консоль.
/// </summary>
	public void RunDebug (int k) {
		Debug.Log ("Рекурсивное решение для " + k + " дисков");
		Stack<int> one = new Stack<int> (),
			two = new Stack<int> (),
			three = new Stack<int> ();
		for (int i = 0; i < k; i++)
			one.Push (k - i);

		try {
			Hanoika_Rekursivka (k, one, two, three);
		} catch (Exception error) {
			Debug.Log ("Ошибка: " + error.Message);
		}

		ShowAllTowers (one, two, three);
	}

	private IEnumerator RecursiveSolutionCoroutine (int k, int one, int two, int three) {
		if (k == 0)
			yield break;
		yield return RecursiveSolutionCoroutine (k - 1, one, three, two);
		yield return Main.MoveDiskFromToCoroutine (one, three);
		yield return RecursiveSolutionCoroutine (k - 1, two, one, three);
	}

	private static void Hanoika_Rekursivka (int k, Stack<int> one, Stack<int> two, Stack<int> three) {
		if (k == 0)
			return;
		Hanoika_Rekursivka (k - 1, one, three, two);
		MoveTo (one, three);
		Hanoika_Rekursivka (k - 1, two, one, three);
	}

	private static void MoveTo (Stack<int> one, Stack<int> two) {
		two.Push (one.Pop ());
	}

	private static void ShowAllTowers (Stack<int> one, Stack<int> two, Stack<int> three) {
		ShowHanoiTower (one);
		ShowHanoiTower (two);
		ShowHanoiTower (three);
	}

	private static void ShowHanoiTower (Stack<int> tower) {
		foreach (int i in tower.ToArray ())
			Debug.Log (i);
		Debug.Log ("Empty");
	}

}
}
