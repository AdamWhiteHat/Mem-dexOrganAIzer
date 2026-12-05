using System;
using System.Linq;
using System.Data.SQLite;
using System.Collections.Generic;

namespace MemédexOrganAIzer._3_CreateDatabase
{
	public static class SqlParametersExtensionMethods
	{
		public static string AsColumnString(this IEnumerable<SQLiteParameter> source)
		{
			return $"[{string.Join("],[", source.Select(s => s.ParameterName.Replace("@", "")))}]";
		}

		public static string AsValuesString(this IEnumerable<SQLiteParameter> source)
		{
			return string.Join(",", source.Select(s => s.ParameterName));
		}

		public static string AsWhereString(this IEnumerable<SQLiteParameter> source)
		{
			return string.Join(" AND ", source.Select(s => $"[{s.ParameterName.Replace("@", "")}] = {s.ParameterName}"));
		}
	}
}
