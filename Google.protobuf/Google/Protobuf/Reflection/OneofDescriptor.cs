using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

public sealed class OneofDescriptor : DescriptorBase
{
	private MessageDescriptor containingType;

	private IList<FieldDescriptor> fields;

	private readonly OneofAccessor accessor;

	public override string Name => Proto.Name;

	internal OneofDescriptorProto Proto { get; }

	public MessageDescriptor ContainingType => containingType;

	public IList<FieldDescriptor> Fields => fields;

	public bool IsSynthetic { get; }

	public OneofAccessor Accessor => accessor;

	[Obsolete("CustomOptions are obsolete. Use the GetOptions method.")]
	public CustomOptions CustomOptions => new CustomOptions(Proto.Options?._extensions?.ValuesByNumber);

	internal OneofDescriptor(OneofDescriptorProto proto, FileDescriptor file, MessageDescriptor parent, int index, string clrName)
		: base(file, file.ComputeFullName(parent, proto.Name), index, parent.Features.MergedWith(proto.Options?.Features))
	{
		Proto = proto;
		containingType = parent;
		file.DescriptorPool.AddSymbol(this);
		IsSynthetic = parent.Proto.Field.FirstOrDefault((FieldDescriptorProto fieldProto) => fieldProto.HasOneofIndex && fieldProto.OneofIndex == index)?.Proto3Optional ?? false;
		accessor = CreateAccessor(clrName);
	}

	public OneofDescriptorProto ToProto()
	{
		return Proto.Clone();
	}

	public OneofOptions GetOptions()
	{
		OneofOptions oneofOptions = Proto.Options?.Clone();
		if (oneofOptions == null)
		{
			return null;
		}
		oneofOptions.Features = null;
		return oneofOptions;
	}

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public T GetOption<T>(Extension<OneofOptions, T> extension)
	{
		T extension2 = Proto.Options.GetExtension(extension);
		if (!(extension2 is IDeepCloneable<T>))
		{
			return extension2;
		}
		return (extension2 as IDeepCloneable<T>).Clone();
	}

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public RepeatedField<T> GetOption<T>(RepeatedExtension<OneofOptions, T> extension)
	{
		return Proto.Options.GetExtension(extension).Clone();
	}

	internal void CrossLink()
	{
		List<FieldDescriptor> list = new List<FieldDescriptor>();
		foreach (FieldDescriptor item in ContainingType.Fields.InDeclarationOrder())
		{
			if (item.ContainingOneof == this)
			{
				list.Add(item);
			}
		}
		fields = new ReadOnlyCollection<FieldDescriptor>(list);
	}

	private OneofAccessor CreateAccessor(string clrName)
	{
		if (clrName == null)
		{
			return null;
		}
		if (IsSynthetic)
		{
			return OneofAccessor.ForSyntheticOneof(this);
		}
		PropertyInfo property = containingType.ClrType.GetProperty(clrName + "Case");
		if (property == null)
		{
			throw new DescriptorValidationException(this, $"Property {clrName}Case not found in {containingType.ClrType}");
		}
		if (!property.CanRead)
		{
			throw new ArgumentException($"Cannot read from property {clrName}Case in {containingType.ClrType}");
		}
		MethodInfo method = containingType.ClrType.GetMethod("Clear" + clrName);
		if (method == null)
		{
			throw new DescriptorValidationException(this, $"Method Clear{clrName} not found in {containingType.ClrType}");
		}
		return OneofAccessor.ForRegularOneof(this, property, method);
	}
}
