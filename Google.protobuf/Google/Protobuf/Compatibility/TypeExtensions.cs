using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace Google.Protobuf.Compatibility;

internal static class TypeExtensions
{
	internal static bool IsAssignableFrom(this Type target, Type c)
	{
		return target.GetTypeInfo().IsAssignableFrom(c.GetTypeInfo());
	}

	[UnconditionalSuppressMessage("Trimming", "IL2072", Justification = "The BaseType of the target will have all properties because of the annotation.")]
	internal static PropertyInfo GetProperty([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.NonPublicProperties)] this Type target, string name)
	{
		while (target != null)
		{
			TypeInfo typeInfo = target.GetTypeInfo();
			PropertyInfo declaredProperty = typeInfo.GetDeclaredProperty(name);
			if (declaredProperty != null && ((declaredProperty.CanRead && declaredProperty.GetMethod.IsPublic) || (declaredProperty.CanWrite && declaredProperty.SetMethod.IsPublic)))
			{
				return declaredProperty;
			}
			target = typeInfo.BaseType;
		}
		return null;
	}

	[UnconditionalSuppressMessage("Trimming", "IL2072", Justification = "The BaseType of the target will have all properties because of the annotation.")]
	internal static MethodInfo GetMethod([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods | DynamicallyAccessedMemberTypes.NonPublicMethods)] this Type target, string name)
	{
		while (target != null)
		{
			TypeInfo typeInfo = target.GetTypeInfo();
			MethodInfo declaredMethod = typeInfo.GetDeclaredMethod(name);
			if (declaredMethod != null && declaredMethod.IsPublic)
			{
				return declaredMethod;
			}
			target = typeInfo.BaseType;
		}
		return null;
	}
}
