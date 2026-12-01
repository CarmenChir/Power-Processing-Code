using UnityEngine;

[System.Serializable]
public class PowerConsumer
{
	public string consumerName;

	[Min(0f)]
		public float powerConsumption;

	public PowerConsumer(string name, float consumption)
	{
		consumerName = name;
		powerConsumption = Mathf.Max(0f, consumption);
	}
}

using System;
using System.Collections.Generic;
using UnityEngine;

public class PowerSystem : MonoBehaviour
{
	[Header("Power Settings")]
	[SerializeField] private float maxPower = 100f;

	[SerializeField] private float currentPower;

	[Header("Power Consumers")]
		[SerializeField] private List<PowerConsumer> powerConsumers =
		new List<PowerConsumer>();

	public event Action<float> OnPowerChanged;
	public event Action OnPowerDepleted;
	public event Action OnPowerRestored;

	public float MaxPower = > maxPower;
	public float CurrentPower = > currentPower;

	private bool isDepleted;

	private void Awake()
	{
		currentPower = maxPower;
		isDepleted = false;
	}

	public void AddPowerConsumer(PowerConsumer consumer)
	{
		if (consumer == null || powerConsumers.Contains(consumer))
			return;

		powerConsumers.Add(consumer);

		UpdatePower();
	}

	public void RemovePowerConsumer(PowerConsumer consumer)
	{
		if (consumer == null)
			return;

		if (powerConsumers.Remove(consumer))
		{
			UpdatePower();
		}
	}

	public void UpdatePower()
	{
		float totalConsumption = 0f;

		foreach(PowerConsumer consumer in powerConsumers)
		{
			if (consumer != null)
			{
				totalConsumption += consumer.powerConsumption;
			}
		}

		currentPower = Mathf.Max(0f, maxPower - totalConsumption);

		OnPowerChanged ? .Invoke(currentPower);

		CheckPowerStatus();
	}

	private void CheckPowerStatus()
	{
		if (currentPower <= 0f && !isDepleted)
		{
			isDepleted = true;
			OnPowerDepleted ? .Invoke();
		}
		else if (currentPower > 0f && isDepleted)
		{
			isDepleted = false;
			OnPowerRestored ? .Invoke();
		}
	}

	public float GetTotalPowerConsumption()
	{
		float total = 0f;

		foreach(PowerConsumer consumer in powerConsumers)
		{
			if (consumer != null)
			{
				total += consumer.powerConsumption;
			}
		}

		return total;
	}

	public void SetMaxPower(float newMaxPower)
	{
		maxPower = Mathf.Max(0f, newMaxPower);
		UpdatePower();
	}
}