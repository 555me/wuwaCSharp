using System;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

public sealed class EnumValueDescriptor : DescriptorBase
{
	internal EnumValueDescriptorProto Proto { get; }

	public override string Name => Proto.Name;

	public int Number => Proto.Number;

	public EnumDescriptor EnumDescriptor { get; }

	[Obsolete("CustomOptions are obsolete. Use the GetOptions() method.")]
	public CustomOptions CustomOptions => new CustomOptions(Proto.Options?._extensions?.ValuesByNumber);

	internal EnumValueDescriptor(EnumValueDescriptorProto proto, FileDescriptor file, EnumDescriptor parent, int index)
		: base(file, parent.FullName + "." + proto.Name, index, parent.Features.MergedWith(proto.Options?.Features))
	{
		Proto = proto;
		EnumDescriptor = parent;
		file.DescriptorPool.AddSymbol(this);
		file.DescriptorPool.AddEnumValue(this);
	}

	public EnumValueDescriptorProto ToProto()
	{
		return Proto.Clone();
	}

	public EnumValueOptions GetOptions()
	{
		EnumValueOptions enumValueOptions = Proto.Options?.Clone();
		if (enumValueOptions == null)
		{
			return null;
		}
		enumValueOptions.Features = null;
		return enumValueOptions;
	}

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public T GetOption<T>(Extension<EnumValueOptions, T> extension)
	{
		T extension2 = Proto.Options.GetExtension(extension);
		if (!(extension2 is IDeepCloneable<T>))
		{
			return extension2;
		}
		return (extension2 as IDeepCloneable<T>).Clone();
	}

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public RepeatedField<T> GetOption<T>(RepeatedExtension<EnumValueOptions, T> extension)
	{
		return Proto.Options.GetExtension(extension).Clone();
	}
}
