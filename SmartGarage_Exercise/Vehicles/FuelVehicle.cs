using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartGarage_Exercise.Vehicles
{
	public abstract class FuelVehicle:Vehicle
	{
		public int FuelPrectage
		{
			get; protected set;
		}

		public FuelVehicle(string modelName, int fuel) : base(modelName)
		{
			FuelPrectage = fuel;
		}

		public virtual  void Refuel()
		{
			Console.WriteLine($"Refueling {ModelName} ...");
			FuelPrectage = 100;
			Console.WriteLine("Refuel Ended");

		}

	}
}
