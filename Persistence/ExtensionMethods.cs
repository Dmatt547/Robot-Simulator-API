using FastMember;
using Npgsql;
using System;
using System.Linq;
using System.Collections.Generic;

namespace robot_controller_api.Persistence
{
    public static class ExtensionMethods
    {
        public static void MapTo<T>(this NpgsqlDataReader dr, T entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            var accessor = TypeAccessor.Create(typeof(T));
            var members = accessor.GetMembers();

            var memberMap = members.ToDictionary(
                m => m.Name.ToLowerInvariant(),
                m => m,
                StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < dr.FieldCount; i++)
            {
                var colName = dr.GetName(i).ToLowerInvariant();
                var value = dr.IsDBNull(i) ? null : dr.GetValue(i);

                if (memberMap.TryGetValue(colName, out var member))
                {
                    try
                    {
                        accessor[entity, member.Name] = value;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[MapTo] Failed to set '{colName}': {ex.Message}");
                    }
                }
                else
                {
                    Console.WriteLine($"[MapTo] Column '{colName}' does not match any model property.");
                }
            }
        }
    }
}
