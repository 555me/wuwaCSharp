using System;

namespace Sharphereal.AOTRedirector.Attributes;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Event)]
public class RedirectAttribute : Attribute
{
	public int RRID;

	public Type DelegateType;

	public SourceFunctionType FunctionType;

	public RedirectAttribute(int rrid, Type _delegateType, SourceFunctionType _functionType)
	{
		RRID = rrid;
		DelegateType = _delegateType;
		FunctionType = _functionType;
	}
}
