/*
 * Copyright (c) 2026 a26emmeh. All rights reserved.
 *
 * You may NOT copy, redistribute, rehost, sell, sublicense, or
 * publish these assets, in original or modified form, except
 * with prior written permission from the copyright holder.
 */

using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using UnityEngine;

public class AudioLayerManager : MonoBehaviour
{
	public GameObject enemyContainer;
	public AudioSource music;
	public AudioSource layer;
	public bool showDebugUi = false;
	public List<ChaseState> states;

	private EnemyMovementHandler[] enemies;
	private bool manual = false;
	private int lastCheck = 0;

	private void Start()
	{
		music.Play();

		layer.mute = true;
		layer.Play();

		enemies = enemyContainer
			.GetComponentsInChildren<EnemyMovementHandler>();
	}

	private void AddLayer()
	{
		layer.timeSamples = music.timeSamples;
		layer.mute = false;
	}

	private void RemoveLayer()
	{
		layer.mute = true;
	}

	[Pure]
	private bool IsIntense()
	{
		if (enemies == null)
		{
			return false;
		}

		return enemies
			.Any(enemy => states.Contains(enemy.state));
	}

	private void Update()
	{
		if (manual || !music || !layer)
		{
			return;
		}

		const float interval = 60f / 110f;
		var current = (int)(music.time / interval);
		if (current == lastCheck || music.time % interval < 0.52f)
		{
			return;
		}

		if (layer.mute && IsIntense())
		{
			AddLayer();
		}

		if (!layer.mute && !IsIntense())
		{
			RemoveLayer();
		}

		lastCheck = current;
	}

	private void OnGUI()
	{
		if (!showDebugUi || !layer)
		{
			return;
		}

		var position = new Rect(20f, 0f, 150f, 140f);
		position.y = (Screen.height / 2f) - (position.height / 2f);

		GUI.BeginGroup(position);
		{
			position.x = 0;
			position.y = 0;
			GUI.Box(position, "Audio layer");

			position.x = 10f;
			position.y = 20f;
			position.height = 20f;
			position.width -= position.x * 2f;
			GUI.Label(position, "Status: " + (manual ? $"<b>{!layer.mute}</b>" : (!layer.mute).ToString()));

			position.y += 15f;
			float time = music.time % (60f / 110f);
			GUI.Label(position, $"Time: {time:F3}" + (time < 0.1f ? " *" : string.Empty));

			position.y += 25f;
			if (GUI.Button(position, "Add"))
			{
				manual = true;
				AddLayer();
			}

			position.y += 25f;
			if (GUI.Button(position, "Remove"))
			{
				manual = true;
				RemoveLayer();
			}

			position.y += 25f;
			if (GUI.Button(position, "Reset"))
			{
				manual = false;
			}
		}
		GUI.EndGroup();
	}
}