using System.Collections.Generic;
using System.Diagnostics;

namespace Google.Protobuf.Reflection;

[DebuggerDisplay("Type = {GetType().Name,nq}, FullName = {FullName}")]
public abstract class DescriptorBase : IDescriptor
{
	internal FeatureSetDescriptor Features { get; }

	public int Index { get; }

	public abstract string Name { get; }

	public string FullName { get; }

	public FileDescriptor File { get; }

	public DescriptorDeclaration Declaration => File.GetDeclaration(this);

	internal DescriptorBase(FileDescriptor file, string fullName, int index, FeatureSetDescriptor features)
	{
		File = file;
		FullName = fullName;
		Index = index;
		Features = features;
	}

	internal virtual IReadOnlyList<DescriptorBase> GetNestedDescriptorListForField(int fieldNumber)
	{
		return null;
	}
}
