using SmartGarage_Exercise.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartGarage_Exercise
{
	public class Drone:IHorizontalMoveble,IVerticalMovable,IChargble
	{
		public int BatteryPercetage
		{
			get; protected set;
		}
		public string ModelName
		{
			get; set;
		}

		public void ChargeBattery()
		{
			Console.WriteLine("Drone Charging");
			BatteryPercetage = 100;
		}

		public void Down()
		{
			throw new NotImplementedException();
		}

		public void MoveLeft()
		{
			throw new NotImplementedException();
		}

		public void MoveRight()
		{
			Console.WriteLine("Drone moves Right");
		}

		public void Up()
		{
			throw new NotImplementedException();
		}
	}
}
