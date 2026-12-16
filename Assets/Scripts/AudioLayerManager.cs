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
	[Range(0f, 1f)] public float initialVolume = 0.25f;
	public List<ChaseState> states;

	private EnemyMovementHandler[] enemies;
	private bool manual = false;
	private int lastCheck = 0;

	private void Start()
	{
		music.volume = initialVolume;
		music.Play();

		layer.volume = initialVolume;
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
}