using System;
using System.Collections.Generic;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

public sealed class ServiceDescriptor : DescriptorBase
{
	public override string Name => Proto.Name;

	internal ServiceDescriptorProto Proto { get; }

	public IList<MethodDescriptor> Methods { get; }

	[Obsolete("CustomOptions are obsolete. Use the GetOptions() method.")]
	public CustomOptions CustomOptions => new CustomOptions(Proto.Options?._extensions?.ValuesByNumber);

	internal ServiceDescriptor(ServiceDescriptorProto proto, FileDescriptor file, int index)
		: base(file, file.ComputeFullName(null, proto.Name), index, file.Features.MergedWith(proto.Options?.Features))
	{
		ServiceDescriptor parent = this;
		Proto = proto;
		Methods = DescriptorUtil.ConvertAndMakeReadOnly(proto.Method, (MethodDescriptorProto method, int i) => new MethodDescriptor(method, file, parent, i));
		file.DescriptorPool.AddSymbol(this);
	}

	internal override IReadOnlyList<DescriptorBase> GetNestedDescriptorListForField(int fieldNumber)
	{
		if (fieldNumber == 2)
		{
			return (IReadOnlyList<DescriptorBase>)Methods;
		}
		return null;
	}

	public ServiceDescriptorProto ToProto()
	{
		return Proto.Clone();
	}

	public MethodDescriptor FindMethodByName(string name)
	{
		return File.DescriptorPool.FindSymbol<MethodDescriptor>(FullName + "." + name);
	}

	public ServiceOptions GetOptions()
	{
		ServiceOptions serviceOptions = Proto.Options?.Clone();
		if (serviceOptions == null)
		{
			return null;
		}
		serviceOptions.Features = null;
		return serviceOptions;
	}

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public T GetOption<T>(Extension<ServiceOptions, T> extension)
	{
		T extension2 = Proto.Options.GetExtension(extension);
		if (!(extension2 is IDeepCloneable<T>))
		{
			return extension2;
		}
		return (extension2 as IDeepCloneable<T>).Clone();
	}

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public RepeatedField<T> GetOption<T>(RepeatedExtension<ServiceOptions, T> extension)
	{
		return Proto.Options.GetExtension(extension).Clone();
	}

	internal void CrossLink()
	{
		foreach (MethodDescriptor method in Methods)
		{
			method.CrossLink();
		}
	}
}
