using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace System.Reflection.Metadata;

[DebuggerDisplay("{AssemblyQualifiedName}")]
internal sealed class TypeName
{
	private readonly int _rankOrModifier;

	private readonly int _nestedNameLength;

	private readonly TypeName _elementOrGenericType;

	private readonly TypeName _declaringType;

	private readonly List<TypeName> _genericArguments;

	private string _name;

	private string _fullName;

	private string _assemblyQualifiedName;

	public string AssemblyQualifiedName => _assemblyQualifiedName ?? (_assemblyQualifiedName = ((AssemblyName == null) ? FullName : (FullName + ", " + AssemblyName.FullName)));

	public AssemblyNameInfo AssemblyName { get; }

	public TypeName DeclaringType
	{
		get
		{
			if (_declaringType == null)
			{
				TypeNameParserHelpers.ThrowInvalidOperation_NotNestedType();
			}
			return _declaringType;
		}
	}

	public string FullName
	{
		get
		{
			if (_fullName == null)
			{
				if (IsConstructedGenericType)
				{
					_fullName = TypeNameParserHelpers.GetGenericTypeFullName(GetGenericTypeDefinition().FullName, CollectionsMarshal.AsSpan(_genericArguments));
				}
				else if (IsArray || IsPointer || IsByRef)
				{
					Span<char> initialBuffer = stackalloc char[128];
					ValueStringBuilder builder = new ValueStringBuilder(initialBuffer);
					builder.Append(GetElementType().FullName);
					_fullName = TypeNameParserHelpers.GetRankOrModifierStringRepresentation(_rankOrModifier, ref builder);
				}
			}
			else if (_nestedNameLength > 0 && _fullName.Length > _nestedNameLength)
			{
				_fullName = _fullName.Substring(0, _nestedNameLength);
			}
			return _fullName;
		}
	}

	public bool IsArray
	{
		get
		{
			if (_rankOrModifier != -1)
			{
				return _rankOrModifier > 0;
			}
			return true;
		}
	}

	public bool IsConstructedGenericType => _genericArguments != null;

	public bool IsSimple => _elementOrGenericType == null;

	public bool IsByRef => _rankOrModifier == -3;

	public bool IsNested => _declaringType != null;

	public bool IsSZArray => _rankOrModifier == -1;

	public bool IsPointer => _rankOrModifier == -2;

	public string Name
	{
		get
		{
			if (_name == null)
			{
				if (IsConstructedGenericType)
				{
					_name = TypeNameParserHelpers.GetName(GetGenericTypeDefinition().FullName).ToString();
				}
				else if (IsPointer || IsByRef || IsArray)
				{
					Span<char> initialBuffer = stackalloc char[64];
					ValueStringBuilder builder = new ValueStringBuilder(initialBuffer);
					builder.Append(GetElementType().Name);
					_name = TypeNameParserHelpers.GetRankOrModifierStringRepresentation(_rankOrModifier, ref builder);
				}
				else if (_nestedNameLength > 0 && _fullName != null)
				{
					_name = TypeNameParserHelpers.GetName(_fullName.AsSpan(0, _nestedNameLength)).ToString();
				}
				else
				{
					_name = TypeNameParserHelpers.GetName(FullName).ToString();
				}
			}
			return _name;
		}
	}

	internal TypeName(string fullName, AssemblyNameInfo assemblyName, TypeName elementOrGenericType = null, TypeName declaringType = null, List<TypeName> genericTypeArguments = null, int rankOrModifier = 0, int nestedNameLength = -1)
	{
		_fullName = fullName;
		AssemblyName = assemblyName;
		_rankOrModifier = rankOrModifier;
		_elementOrGenericType = elementOrGenericType;
		_declaringType = declaringType;
		_nestedNameLength = nestedNameLength;
		_genericArguments = genericTypeArguments;
	}

	public TypeName GetElementType()
	{
		if (!IsArray && !IsPointer && !IsByRef)
		{
			TypeNameParserHelpers.ThrowInvalidOperation_NoElement();
		}
		return _elementOrGenericType;
	}

	public TypeName GetGenericTypeDefinition()
	{
		if (!IsConstructedGenericType)
		{
			TypeNameParserHelpers.ThrowInvalidOperation_NotGenericType();
		}
		return _elementOrGenericType;
	}

	public int GetArrayRank()
	{
		if (_rankOrModifier != -1 && _rankOrModifier <= 0)
		{
			TypeNameParserHelpers.ThrowInvalidOperation_HasToBeArrayClass();
		}
		if (_rankOrModifier != -1)
		{
			return _rankOrModifier;
		}
		return 1;
	}

	public ReadOnlySpan<TypeName> GetGenericArguments()
	{
		return CollectionsMarshal.AsSpan(_genericArguments);
	}
}
