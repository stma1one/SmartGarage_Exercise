using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartGarage_Exercise.Vehicles
{
	/// <summary>
	/// מייצג אופנוע בעל מנוע דלק.
	/// </summary>
	public class Motorcycle:FuelVehicle
	{
		/// <summary>
		/// שם הדגם של האופנוע.
		/// </summary>

		/// <summary>
		/// בנאי ליצירת אופנוע חדש.
		/// </summary>
		/// <param name="model">שם דגם האופנוע.</param>
		/// <param name="fuel">כמות הדלק ההתחלתית.</param>
		public Motorcycle(string model, int fuel) : base(model, fuel) { }
		
		/// <summary>
		/// מבצע פעולת נסיעה הצורכת דלק (בצורה שונה ממכונית).
		/// </summary>
		public override void Drive()
		{
			if (FuelPrectage > 5)
			{
				FuelPrectage -= 5;
				Console.WriteLine($"The motorcycle {ModelName} goes 'Neeeeow'. Fuel left: {FuelPrectage}%");
			}
			else
			{
				Console.WriteLine($"The motorcycle {ModelName} cannot drive. No fuel.");
			}
		}

		/// <summary>
		/// מתדלק את האופנוע למקסימום.
		/// </summary>
		public override void Refuel()
		{
			Console.WriteLine("Shutting down engine");
			base.Refuel();
		}

		/// <summary>
		/// מזיז את האופנוע שמאלה.
		/// </summary>
		public override void MoveLeft()
		{
			Console.WriteLine($"Motorcycle {ModelName} leans left.");
		}

		/// <summary>
		/// מזיז את האופנוע ימינה.
		/// </summary>
		public override void MoveRight()
		{
			Console.WriteLine($"Motorcycle {ModelName} leans right.");
		}
	}

}
