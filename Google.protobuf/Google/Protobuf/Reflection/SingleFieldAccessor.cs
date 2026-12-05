using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace Google.Protobuf.Reflection;

internal sealed class SingleFieldAccessor : FieldAccessorBase
{
	private readonly Action<IMessage, object> setValueDelegate;

	private readonly Action<IMessage> clearDelegate;

	private readonly Func<IMessage, bool> hasDelegate;

	internal SingleFieldAccessor([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicMethods | DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.NonPublicProperties)] Type messageType, PropertyInfo property, FieldDescriptor descriptor)
		: base(property, descriptor)
	{
		SingleFieldAccessor singleFieldAccessor = this;
		if (!property.CanWrite)
		{
			throw new ArgumentException("Not all required properties/methods available");
		}
		setValueDelegate = ReflectionUtil.CreateActionIMessageObject(property.GetSetMethod());
		if (descriptor.FieldType == FieldType.Message)
		{
			hasDelegate = (IMessage message) => singleFieldAccessor.GetValue(message) != null;
			clearDelegate = (IMessage message) =>
			{
				singleFieldAccessor.SetValue(message, null);
			};
		}
		else if (descriptor.RealContainingOneof != null)
		{
			OneofAccessor oneofAccessor = descriptor.RealContainingOneof.Accessor;
			hasDelegate = (IMessage message) => oneofAccessor.GetCaseFieldDescriptor(message) == descriptor;
			clearDelegate = (IMessage message) =>
			{
				if (oneofAccessor.GetCaseFieldDescriptor(message) == descriptor)
				{
					oneofAccessor.Clear(message);
				}
			};
		}
		else if (descriptor.HasPresence)
		{
			MethodInfo getMethod = messageType.GetRuntimeProperty("Has" + property.Name).GetMethod;
			if (getMethod == null)
			{
				throw new ArgumentException("Not all required properties/methods are available");
			}
			hasDelegate = ReflectionUtil.CreateFuncIMessageBool(getMethod);
			MethodInfo runtimeMethod = messageType.GetRuntimeMethod("Clear" + property.Name, ReflectionUtil.EmptyTypes);
			if (runtimeMethod == null)
			{
				throw new ArgumentException("Not all required properties/methods are available");
			}
			clearDelegate = ReflectionUtil.CreateActionIMessage(runtimeMethod);
		}
		else
		{
			hasDelegate = (IMessage message) =>
			{
				throw new InvalidOperationException("Presence is not implemented for this field");
			};
			object defaultValue = GetDefaultValue(descriptor);
			clearDelegate = (IMessage message) =>
			{
				singleFieldAccessor.SetValue(message, defaultValue);
			};
		}
	}

	private static object GetDefaultValue(FieldDescriptor descriptor)
	{
		switch (descriptor.FieldType)
		{
		case FieldType.Bool:
			return false;
		case FieldType.Bytes:
			return ByteString.Empty;
		case FieldType.String:
			return "";
		case FieldType.Double:
			return 0.0;
		case FieldType.Int32:
		case FieldType.SFixed32:
		case FieldType.SInt32:
		case FieldType.Enum:
			return 0;
		case FieldType.Fixed32:
		case FieldType.UInt32:
			return 0u;
		case FieldType.UInt64:
		case FieldType.Fixed64:
			return 0uL;
		case FieldType.Int64:
		case FieldType.SFixed64:
		case FieldType.SInt64:
			return 0L;
		case FieldType.Float:
			return 0f;
		case FieldType.Group:
		case FieldType.Message:
			return null;
		default:
			throw new ArgumentException("Invalid field type");
		}
	}

	public override void Clear(IMessage message)
	{
		clearDelegate(message);
	}

	public override bool HasValue(IMessage message)
	{
		return hasDelegate(message);
	}

	public override void SetValue(IMessage message, object value)
	{
		setValueDelegate(message, value);
	}
}
