using System;
using System.Collections.Generic;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

public sealed class EnumDescriptor : DescriptorBase
{
	internal EnumDescriptorProto Proto { get; }

	public override string Name => Proto.Name;

	public Type ClrType { get; }

	public MessageDescriptor ContainingType { get; }

	public IList<EnumValueDescriptor> Values { get; }

	[Obsolete("CustomOptions are obsolete. Use the GetOptions() method.")]
	public CustomOptions CustomOptions => new CustomOptions(Proto.Options?._extensions?.ValuesByNumber);

	internal EnumDescriptor(EnumDescriptorProto proto, FileDescriptor file, MessageDescriptor parent, int index, Type clrType)
		: base(file, file.ComputeFullName(parent, proto.Name), index, (parent?.Features ?? file.Features).MergedWith(proto.Options?.Features))
	{
		EnumDescriptor parent2 = this;
		Proto = proto;
		ClrType = clrType;
		ContainingType = parent;
		if (proto.Value.Count == 0)
		{
			throw new DescriptorValidationException(this, "Enums must contain at least one value.");
		}
		Values = DescriptorUtil.ConvertAndMakeReadOnly(proto.Value, (EnumValueDescriptorProto value, int i) => new EnumValueDescriptor(value, file, parent2, i));
		File.DescriptorPool.AddSymbol(this);
	}

	public EnumDescriptorProto ToProto()
	{
		return Proto.Clone();
	}

	internal override IReadOnlyList<DescriptorBase> GetNestedDescriptorListForField(int fieldNumber)
	{
		if (fieldNumber == 2)
		{
			return (IReadOnlyList<DescriptorBase>)Values;
		}
		return null;
	}

	public EnumValueDescriptor FindValueByNumber(int number)
	{
		return File.DescriptorPool.FindEnumValueByNumber(this, number);
	}

	public EnumValueDescriptor FindValueByName(string name)
	{
		return File.DescriptorPool.FindEnumValueByName(this, name);
	}

	public EnumOptions GetOptions()
	{
		EnumOptions enumOptions = Proto.Options?.Clone();
		if (enumOptions == null)
		{
			return null;
		}
		enumOptions.Features = null;
		return enumOptions;
	}

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public T GetOption<T>(Extension<EnumOptions, T> extension)
	{
		T extension2 = Proto.Options.GetExtension(extension);
		if (!(extension2 is IDeepCloneable<T>))
		{
			return extension2;
		}
		return (extension2 as IDeepCloneable<T>).Clone();
	}

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public RepeatedField<T> GetOption<T>(RepeatedExtension<EnumOptions, T> extension)
	{
		return Proto.Options.GetExtension(extension).Clone();
	}
}
