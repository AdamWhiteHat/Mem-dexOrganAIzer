using System;
using System.Linq;
using System.Data;
using System.Data.SQLite;
using System.Collections.Generic;

namespace MemédexOrganAIzer._3_CreateDatabase
{
    public static class SQLiteHelper
    {
        public static SQLiteParameter GetParameter<T>(string name, T value)
        {
            return new SQLiteParameter($"@{name}", _typeToDbTypeDictionary[typeof(T)])
            {
                Value = (value == null) ? DBNull.Value : (object)value,
                Direction = ParameterDirection.Input
            };
        }

        private static Dictionary<Type, DbType> _typeToDbTypeDictionary = new Dictionary<Type, DbType>
        {
            {typeof(bool), DbType.Boolean},
            {typeof(char), DbType.SByte},
            {typeof(byte),  DbType.Byte},
            {typeof(sbyte), DbType.SByte},
            {typeof(short), DbType.Int16},
            {typeof(ushort), DbType.UInt16},
            {typeof(int), DbType.Int32},
            {typeof(uint), DbType.UInt32},
            {typeof(long), DbType.Int64},
            {typeof(ulong), DbType.UInt64},
            {typeof(float), DbType.Single},
            {typeof(double), DbType.Double},
            {typeof(decimal), DbType.Decimal},
            {typeof(DateTime),  DbType.DateTime2},
            {typeof(Guid),  DbType.Guid},
            {typeof(string),  DbType.String},
            {typeof(byte[]), DbType.Binary},
            {typeof(object), DbType.Object}
        };

        private static Dictionary<Type, string> _typeToScriptString = new Dictionary<Type, string>
        {
            {typeof(bool),      "BIT"},
            {typeof(char),      "CHAR"},
            {typeof(byte),      "INT8"},
            {typeof(sbyte),     "INT8"},
            {typeof(short),     "INT16"},
            {typeof(ushort),    "UINT16"},
            {typeof(int),       "INT32"},
            {typeof(uint),      "UINT32"},
            {typeof(long),      "INT32"},
            {typeof(ulong),     "UINT64"},
            {typeof(float),     "FLOAT (23)"},
            {typeof(double),    "FLOAT (53)"} ,
            {typeof(decimal),   "FLOAT (96)"},
            {typeof(DateTime),  "DATETIME2 (7)"},
            {typeof(Guid),      "UNIQUEIDENTIFIER"},
            {typeof(string),    "TEXT"},
            {typeof(byte[]),    "BLOB"},
            //{typeof(object),    ""}
        };
    }
}
