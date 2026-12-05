namespace Terrasoft.Core.Process
{

	using System;
	using System.Collections.Generic;
	using System.Collections.ObjectModel;
	using System.Drawing;
	using System.Globalization;
	using System.Text;
	using Terrasoft.Common;
	using Terrasoft.Core;
	using Terrasoft.Core.Configuration;
	using Terrasoft.Core.DB;
	using Terrasoft.Core.Entities;
	using Terrasoft.Core.Process;
	using Terrasoft.Core.Process.Configuration;

	#region Class: UsrProcess_bc5aa47MethodsWrapper

	/// <exclude/>
	public class UsrProcess_bc5aa47MethodsWrapper : ProcessModel
	{

		public UsrProcess_bc5aa47MethodsWrapper(Process process)
			: base(process) {
			AddScriptTaskMethod("ScriptTask1Execute", ScriptTask1Execute);
		}

		#region Methods: Private

		private bool ScriptTask1Execute(ProcessExecutingContext context) {
			Guid driveTypeId = Get<Guid>("DrivetypeIdParameter");
			 
			var esq = new EntitySchemaQuery(
			    UserConnection.EntitySchemaManager,
			    "UsrYacht"
			);
			 
			var passengerCountColumn = esq.AddColumn("UsrPassengerCount");
			var priceColumn = esq.AddColumn("UsrPrice");
			 
			var driveTypeFilter = esq.CreateFilterWithParameters(
			    FilterComparisonType.Equal,
			    "UsrYachtdrive",
			    driveTypeId
			);
			 
			esq.Filters.Add(driveTypeFilter);
			 
			string sqlText = esq.GetSelectQuery(UserConnection).GetSqlText();
			Set("sqltext", sqlText);
			 
			var yachts = esq.GetEntityCollection(UserConnection);
			 
			decimal sumTicketPrices = 0m;
			int validYachtCount = 0;
			 
			foreach (var yacht in yachts)
			{
			    decimal passengerCount = yacht.GetTypedColumnValue<decimal>(
			        passengerCountColumn.Name
			    );
			 
			    if (passengerCount <= 0m)
			    {
			        continue;
			    }
			 
			    decimal price = yacht.GetTypedColumnValue<decimal>(priceColumn.Name);
			 
			    sumTicketPrices += price / passengerCount;
			    validYachtCount++;
			}
			 
			decimal averageTicketPrice = validYachtCount > 0
			    ? sumTicketPrices / validYachtCount
			    : 0m;
			 
			Set("avegareticketpriceParameter", averageTicketPrice);
			 
			return true;
		}

		#endregion

	}

	#endregion

}

