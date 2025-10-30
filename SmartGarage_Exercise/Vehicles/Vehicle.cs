using SmartGarage_Exercise.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartGarage_Exercise.Vehicles
{
	public abstract class Vehicle:IHorizontalMoveble
	{
		public string ModelName
		{
			get; init;
		}
		public Vehicle(string modelName)
		{
			ModelName = modelName;
		}

		public abstract void Drive();
		public abstract void MoveLeft();
		public abstract void MoveRight();

	}
}
