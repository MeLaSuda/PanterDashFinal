using UnityEngine;
using System.Collections;
using MoreMountains.Tools;
using System;
using System.Collections.Generic;

namespace MoreMountains.Tools
{	
	public class MultipleObjectPoolerTester : MonoBehaviour 
	{
		[InspectorButtonAttribute("DisableClouds")]
		public bool DisableCloudsBtn;
		[InspectorButtonAttribute("EnableClouds")]
		public bool EnableCloudsBtn;
		[InspectorButtonAttribute("ResetCounters")]
		public bool ResetCountersBtn;

		public MMMultipleObjectPooler[] _objectPoolersList;

		void Start () 
		{
			_objectPoolersList = FindObjectsOfType (typeof(MMMultipleObjectPooler)) as MMMultipleObjectPooler[];
		}

		public virtual void DisableClouds()
		{
			foreach (MMMultipleObjectPooler pooler in _objectPoolersList)
			{
				pooler.EnableObjects ("maize", false);
			}
		}

		public virtual void EnableClouds()
		{
			foreach (MMMultipleObjectPooler pooler in _objectPoolersList)
			{
				pooler.EnableObjects ("maize", true);
			}
		}

		public virtual void ResetCounters()
		{
			foreach (MMMultipleObjectPooler pooler in _objectPoolersList)
			{
				pooler.ResetCurrentIndex ();
			}
		}




	}
}
