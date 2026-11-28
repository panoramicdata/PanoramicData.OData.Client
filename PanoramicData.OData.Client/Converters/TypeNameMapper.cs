using System.Reflection;

namespace PanoramicData.OData.Client.Converters;

/// <summary>
/// Maps .NET type names to OData @odata.type annotation values.
/// </summary>
internal static class TypeNameMapper
{
	/// <summary>
	/// Gets the OData type name for a .NET type, with a leading # prefix.
	/// </summary>
	public static string GetODataTypeName(Type type)
	{
		ArgumentNullException.ThrowIfNull(type);

		var attr = type.GetCustomAttribute<ODataTypeAnnotationAttribute>();

		if (!string.IsNullOrEmpty(attr?.TypeName))
		{
			return EnsureHashPrefix(attr.TypeName);
		}

		var typeName = type.FullName ?? type.Name;

		if (type.IsGenericType)
		{
			var backtickIndex = typeName.IndexOf('`', StringComparison.Ordinal);
			if (backtickIndex > 0)
			{
				typeName = typeName[..backtickIndex];
			}
		}

		return EnsureHashPrefix(typeName);
	}

	private static string EnsureHashPrefix(string typeName) =>
		typeName.StartsWith('#') ? typeName : $"#{typeName}";
}
