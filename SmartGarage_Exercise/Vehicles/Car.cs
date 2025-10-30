using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartGarage_Exercise.Vehicles;
	

		/// <summary>
		/// מייצגת מכונית בעלת מנוע דלק.
		/// </summary>
		public class Car:FuelVehicle
		{
	/// <summary>
	/// שם הדגם של המכונית.
	/// </summary>

	/// <summary>
	/// בנאי ליצירת מכונית חדשה.
	/// </summary>
	/// <param name="model">שם דגם המכונית.</param>
	/// <param name="fuel">כמות הדלק ההתחלתית.</param>
	public Car(string model, int fuel) : base(model, fuel) { }
			

			/// <summary>
			/// מבצע פעולת נסיעה הצורכת דלק.
			/// </summary>
			public override void Drive()
			{
				if (FuelPrectage > 10)
				{
					FuelPrectage -= 10;
					Console.WriteLine($"The car {ModelName} goes 'Vroom Vroom'. Fuel left: {FuelPrectage}%");
				}
				else
				{
					Console.WriteLine($"The car {ModelName} cannot drive. No fuel.");
				}
			}

			/// <summary>
			/// מתדלק את המכונית למקסימום.
			/// </summary>
			

			/// <summary>
			/// מזיז את המכונית שמאלה.
			/// </summary>
			public override void MoveLeft()
			{
				Console.WriteLine($"Car {ModelName} turns left.");
			}

			/// <summary>
			/// מזיז את המכונית ימינה.
			/// </summary>
			public override void MoveRight()
			{
				Console.WriteLine($"Car {ModelName} turns right.");
			}
		}

	
