using System;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

public sealed class MethodDescriptor : DescriptorBase
{
	public ServiceDescriptor Service { get; }

	public MessageDescriptor InputType { get; private set; }

	public MessageDescriptor OutputType { get; private set; }

	public bool IsClientStreaming => Proto.ClientStreaming;

	public bool IsServerStreaming => Proto.ServerStreaming;

	[Obsolete("CustomOptions are obsolete. Use the GetOptions() method.")]
	public CustomOptions CustomOptions => new CustomOptions(Proto.Options?._extensions?.ValuesByNumber);

	internal MethodDescriptorProto Proto { get; private set; }

	public override string Name => Proto.Name;

	public MethodOptions GetOptions()
	{
		MethodOptions methodOptions = Proto.Options?.Clone();
		if (methodOptions == null)
		{
			return null;
		}
		methodOptions.Features = null;
		return methodOptions;
	}

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public T GetOption<T>(Extension<MethodOptions, T> extension)
	{
		T extension2 = Proto.Options.GetExtension(extension);
		if (!(extension2 is IDeepCloneable<T> deepCloneable))
		{
			return extension2;
		}
		return deepCloneable.Clone();
	}

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public RepeatedField<T> GetOption<T>(RepeatedExtension<MethodOptions, T> extension)
	{
		return Proto.Options.GetExtension(extension).Clone();
	}

	internal MethodDescriptor(MethodDescriptorProto proto, FileDescriptor file, ServiceDescriptor parent, int index)
		: base(file, parent.FullName + "." + proto.Name, index, parent.Features.MergedWith(proto.Options?.Features))
	{
		Proto = proto;
		Service = parent;
		file.DescriptorPool.AddSymbol(this);
	}

	public MethodDescriptorProto ToProto()
	{
		return Proto.Clone();
	}

	internal void CrossLink()
	{
		if (!(File.DescriptorPool.LookupSymbol(Proto.InputType, this) is MessageDescriptor inputType))
		{
			throw new DescriptorValidationException(this, "\"" + Proto.InputType + "\" is not a message type.");
		}
		InputType = inputType;
		if (!(File.DescriptorPool.LookupSymbol(Proto.OutputType, this) is MessageDescriptor outputType))
		{
			throw new DescriptorValidationException(this, "\"" + Proto.OutputType + "\" is not a message type.");
		}
		OutputType = outputType;
	}
}
