namespace PanoramicData.OData.Client.Converters;

/// <summary>
/// Attribute to mark types that should always include the @odata.type annotation,
/// even when not used polymorphically.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = true)]
public class ODataTypeAnnotationAttribute : Attribute
{
	/// <summary>
	/// Gets or sets whether to always include the @odata.type annotation.
	/// </summary>
	public bool AlwaysInclude { get; set; } = true;

	/// <summary>
	/// Gets or sets the custom OData type name to use instead of the default.
	/// If null, the type name is derived from the .NET type's full name.
	/// </summary>
	public string? TypeName { get; set; }
}
