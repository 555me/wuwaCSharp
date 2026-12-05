using System;

namespace Google.Protobuf.Reflection;

public sealed class DescriptorValidationException : Exception
{
	public string ProblemSymbolName { get; }

	public string Description { get; }

	internal DescriptorValidationException(IDescriptor problemDescriptor, string description)
		: base(problemDescriptor.FullName + ": " + description)
	{
		ProblemSymbolName = problemDescriptor.FullName;
		Description = description;
	}

	internal DescriptorValidationException(IDescriptor problemDescriptor, string description, Exception cause)
		: base(problemDescriptor.FullName + ": " + description, cause)
	{
		ProblemSymbolName = problemDescriptor.FullName;
		Description = description;
	}
}
