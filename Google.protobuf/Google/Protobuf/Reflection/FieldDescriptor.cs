using System;
using System.Reflection;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

public sealed class FieldDescriptor : DescriptorBase, IComparable<FieldDescriptor>
{
	private EnumDescriptor enumType;

	private MessageDescriptor extendeeType;

	private MessageDescriptor messageType;

	private IFieldAccessor accessor;

	public MessageDescriptor ContainingType { get; }

	public OneofDescriptor ContainingOneof { get; }

	public OneofDescriptor RealContainingOneof
	{
		get
		{
			OneofDescriptor containingOneof = ContainingOneof;
			if (containingOneof == null || containingOneof.IsSynthetic)
			{
				return null;
			}
			return ContainingOneof;
		}
	}

	public string JsonName { get; }

	public string PropertyName { get; }

	public bool HasPresence
	{
		get
		{
			if (Extension == null)
			{
				if (!IsRepeated)
				{
					if (!IsMap)
					{
						if (FieldType != FieldType.Message)
						{
							if (FieldType != FieldType.Group)
							{
								if (ContainingOneof == null)
								{
									return Features.FieldPresence != FeatureSet.Types.FieldPresence.Implicit;
								}
								return true;
							}
							return true;
						}
						return true;
					}
					return false;
				}
				return false;
			}
			return !Extension.IsRepeated;
		}
	}

	internal FieldDescriptorProto Proto { get; }

	public Extension Extension { get; }

	public override string Name => Proto.Name;

	public IFieldAccessor Accessor => accessor;

	public bool IsRepeated => Proto.Label == FieldDescriptorProto.Types.Label.Repeated;

	public bool IsRequired => Features.FieldPresence == FeatureSet.Types.FieldPresence.LegacyRequired;

	public bool IsMap
	{
		get
		{
			if (FieldType == FieldType.Message)
			{
				return messageType.IsMapEntry;
			}
			return false;
		}
	}

	public bool IsPacked => Features.RepeatedFieldEncoding == FeatureSet.Types.RepeatedFieldEncoding.Packed;

	public bool IsExtension => Proto.HasExtendee;

	public FieldType FieldType { get; private set; }

	public int FieldNumber => Proto.Number;

	public EnumDescriptor EnumType
	{
		get
		{
			if (FieldType != FieldType.Enum)
			{
				throw new InvalidOperationException("EnumType is only valid for enum fields.");
			}
			return enumType;
		}
	}

	public MessageDescriptor MessageType
	{
		get
		{
			if (FieldType != FieldType.Message && FieldType != FieldType.Group)
			{
				throw new InvalidOperationException("MessageType is only valid for message or group fields.");
			}
			return messageType;
		}
	}

	public MessageDescriptor ExtendeeType
	{
		get
		{
			if (!Proto.HasExtendee)
			{
				throw new InvalidOperationException("ExtendeeType is only valid for extension fields.");
			}
			return extendeeType;
		}
	}

	[Obsolete("CustomOptions are obsolete. Use the GetOptions() method.")]
	public CustomOptions CustomOptions => new CustomOptions(Proto.Options?._extensions?.ValuesByNumber);

	public FieldDescriptorProto ToProto()
	{
		return Proto.Clone();
	}

	internal FieldDescriptor(FieldDescriptorProto proto, FileDescriptor file, MessageDescriptor parent, int index, string propertyName, Extension extension)
		: base(file, file.ComputeFullName(parent, proto.Name), index, GetDirectParentFeatures(proto, file, parent).MergedWith(InferFeatures(file, proto)).MergedWith(proto.Options?.Features))
	{
		Proto = proto;
		if (proto.HasType)
		{
			FieldType = GetFieldTypeFromProtoType(proto.Type);
			if (FieldType == FieldType.Message && Features.MessageEncoding == FeatureSet.Types.MessageEncoding.Delimited)
			{
				FieldType = FieldType.Group;
			}
		}
		if (FieldNumber <= 0)
		{
			throw new DescriptorValidationException(this, "Field numbers must be positive integers.");
		}
		ContainingType = parent;
		if (proto.HasOneofIndex)
		{
			if (proto.OneofIndex < 0 || proto.OneofIndex >= parent.Proto.OneofDecl.Count)
			{
				throw new DescriptorValidationException(this, "FieldDescriptorProto.oneof_index is out of range for type " + parent.Name);
			}
			ContainingOneof = parent.Oneofs[proto.OneofIndex];
		}
		file.DescriptorPool.AddSymbol(this);
		PropertyName = propertyName;
		Extension = extension;
		JsonName = ((Proto.JsonName.Length == 0) ? JsonFormatter.ToJsonName(Proto.Name) : Proto.JsonName);
	}

	private static FeatureSetDescriptor GetDirectParentFeatures(FieldDescriptorProto proto, FileDescriptor file, MessageDescriptor parent)
	{
		if (parent != null)
		{
			if (proto.OneofIndex < 0 || proto.OneofIndex >= parent.Proto.OneofDecl.Count)
			{
				return parent.Features;
			}
			return parent.Oneofs[proto.OneofIndex].Features;
		}
		return file.Features;
	}

	private static FeatureSet InferFeatures(FileDescriptor file, FieldDescriptorProto proto)
	{
		if (file.Edition >= Edition._2023)
		{
			return null;
		}
		FeatureSet featureSet = null;
		if (proto.Label == FieldDescriptorProto.Types.Label.Required)
		{
			if (featureSet == null)
			{
				featureSet = new FeatureSet();
			}
			featureSet.FieldPresence = FeatureSet.Types.FieldPresence.LegacyRequired;
		}
		if (proto.Type == FieldDescriptorProto.Types.Type.Group)
		{
			if (featureSet == null)
			{
				featureSet = new FeatureSet();
			}
			featureSet.MessageEncoding = FeatureSet.Types.MessageEncoding.Delimited;
		}
		if (file.Edition == Edition.Proto2)
		{
			FieldOptions options = proto.Options;
			if (options != null && options.Packed)
			{
				if (featureSet == null)
				{
					featureSet = new FeatureSet();
				}
				featureSet.RepeatedFieldEncoding = FeatureSet.Types.RepeatedFieldEncoding.Packed;
			}
		}
		if (file.Edition == Edition.Proto3)
		{
			FieldOptions options2 = proto.Options;
			if (options2 != null && !options2.Packed)
			{
				if (featureSet == null)
				{
					featureSet = new FeatureSet();
				}
				featureSet.RepeatedFieldEncoding = FeatureSet.Types.RepeatedFieldEncoding.Expanded;
			}
		}
		return featureSet;
	}

	private static FieldType GetFieldTypeFromProtoType(FieldDescriptorProto.Types.Type type)
	{
		return type switch
		{
			FieldDescriptorProto.Types.Type.Double => FieldType.Double, 
			FieldDescriptorProto.Types.Type.Float => FieldType.Float, 
			FieldDescriptorProto.Types.Type.Int64 => FieldType.Int64, 
			FieldDescriptorProto.Types.Type.Uint64 => FieldType.UInt64, 
			FieldDescriptorProto.Types.Type.Int32 => FieldType.Int32, 
			FieldDescriptorProto.Types.Type.Fixed64 => FieldType.Fixed64, 
			FieldDescriptorProto.Types.Type.Fixed32 => FieldType.Fixed32, 
			FieldDescriptorProto.Types.Type.Bool => FieldType.Bool, 
			FieldDescriptorProto.Types.Type.String => FieldType.String, 
			FieldDescriptorProto.Types.Type.Group => FieldType.Group, 
			FieldDescriptorProto.Types.Type.Message => FieldType.Message, 
			FieldDescriptorProto.Types.Type.Bytes => FieldType.Bytes, 
			FieldDescriptorProto.Types.Type.Uint32 => FieldType.UInt32, 
			FieldDescriptorProto.Types.Type.Enum => FieldType.Enum, 
			FieldDescriptorProto.Types.Type.Sfixed32 => FieldType.SFixed32, 
			FieldDescriptorProto.Types.Type.Sfixed64 => FieldType.SFixed64, 
			FieldDescriptorProto.Types.Type.Sint32 => FieldType.SInt32, 
			FieldDescriptorProto.Types.Type.Sint64 => FieldType.SInt64, 
			_ => throw new ArgumentException("Invalid type specified"), 
		};
	}

	public int CompareTo(FieldDescriptor other)
	{
		if (other.ContainingType != ContainingType)
		{
			throw new ArgumentException("FieldDescriptors can only be compared to other FieldDescriptors for fields of the same message type.");
		}
		return FieldNumber - other.FieldNumber;
	}

	public FieldOptions GetOptions()
	{
		FieldOptions fieldOptions = Proto.Options?.Clone();
		if (fieldOptions == null)
		{
			return null;
		}
		fieldOptions.Features = null;
		return fieldOptions;
	}

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public T GetOption<T>(Extension<FieldOptions, T> extension)
	{
		T extension2 = Proto.Options.GetExtension(extension);
		if (!(extension2 is IDeepCloneable<T>))
		{
			return extension2;
		}
		return (extension2 as IDeepCloneable<T>).Clone();
	}

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public RepeatedField<T> GetOption<T>(RepeatedExtension<FieldOptions, T> extension)
	{
		return Proto.Options.GetExtension(extension).Clone();
	}

	internal void CrossLink()
	{
		if (Proto.HasTypeName)
		{
			IDescriptor descriptor = File.DescriptorPool.LookupSymbol(Proto.TypeName, this);
			if (!Proto.HasType)
			{
				if (descriptor is MessageDescriptor)
				{
					FieldType = ((Features.MessageEncoding == FeatureSet.Types.MessageEncoding.Delimited) ? FieldType.Group : FieldType.Message);
				}
				else
				{
					if (!(descriptor is EnumDescriptor))
					{
						throw new DescriptorValidationException(this, "\"" + Proto.TypeName + "\" is not a type.");
					}
					FieldType = FieldType.Enum;
				}
			}
			if (FieldType == FieldType.Message || FieldType == FieldType.Group)
			{
				if (!(descriptor is MessageDescriptor messageDescriptor))
				{
					throw new DescriptorValidationException(this, "\"" + Proto.TypeName + "\" is not a message type.");
				}
				messageType = messageDescriptor;
				MessageOptions options = messageDescriptor.Proto.Options;
				if (options == null || !options.MapEntry)
				{
					MessageDescriptor containingType = ContainingType;
					if (containingType == null || containingType.Proto.Options?.MapEntry != true)
					{
						goto IL_0143;
					}
				}
				FieldType = FieldType.Message;
				goto IL_0143;
			}
			if (FieldType != FieldType.Enum)
			{
				throw new DescriptorValidationException(this, "Field with primitive type has type_name.");
			}
			if (!(descriptor is EnumDescriptor enumDescriptor))
			{
				throw new DescriptorValidationException(this, "\"" + Proto.TypeName + "\" is not an enum type.");
			}
			enumType = enumDescriptor;
		}
		else if (FieldType == FieldType.Message || FieldType == FieldType.Enum)
		{
			throw new DescriptorValidationException(this, "Field with message or enum type missing type_name.");
		}
		goto IL_01c9;
		IL_01c9:
		if (Proto.HasExtendee)
		{
			extendeeType = File.DescriptorPool.LookupSymbol(Proto.Extendee, this) as MessageDescriptor;
		}
		File.DescriptorPool.AddFieldByNumber(this);
		if (ContainingType != null && ContainingType.Proto.Options != null && ContainingType.Proto.Options.MessageSetWireFormat)
		{
			throw new DescriptorValidationException(this, "MessageSet format is not supported.");
		}
		accessor = CreateAccessor();
		return;
		IL_0143:
		if (Proto.HasDefaultValue)
		{
			throw new DescriptorValidationException(this, "Messages can't have default values.");
		}
		goto IL_01c9;
	}

	private IFieldAccessor CreateAccessor()
	{
		if (Extension != null)
		{
			return new ExtensionAccessor(this);
		}
		if (PropertyName == null)
		{
			return null;
		}
		PropertyInfo property = ContainingType.ClrType.GetProperty(PropertyName);
		if (property == null)
		{
			throw new DescriptorValidationException(this, $"Property {PropertyName} not found in {ContainingType.ClrType}");
		}
		if (!IsMap)
		{
			if (!IsRepeated)
			{
				return new SingleFieldAccessor(ContainingType.ClrType, property, this);
			}
			return new RepeatedFieldAccessor(property, this);
		}
		return new MapFieldAccessor(property, this);
	}
}
