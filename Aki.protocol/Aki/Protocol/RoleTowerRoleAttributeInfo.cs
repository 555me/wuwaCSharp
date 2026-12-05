using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerRoleAttributeInfo : IMessage<RoleTowerRoleAttributeInfo>, IMessage, IEquatable<RoleTowerRoleAttributeInfo>, IDeepCloneable<RoleTowerRoleAttributeInfo>, IBufferMessage
{
	private static readonly MessageParser<RoleTowerRoleAttributeInfo> _parser = new MessageParser<RoleTowerRoleAttributeInfo>((Func<RoleTowerRoleAttributeInfo>)(() => new RoleTowerRoleAttributeInfo()));

	private UnknownFieldSet _unknownFields;

	public const int RolePropFieldNumber = 1;

	private RolePropInfo roleProp_;

	public const int PhantomInfosFieldNumber = 3;

	private static readonly FieldCodec<RoleTowerPhantomAttributeInfo> _repeated_phantomInfos_codec = FieldCodec.ForMessage<RoleTowerPhantomAttributeInfo>(26u, RoleTowerPhantomAttributeInfo.Parser);

	private readonly RepeatedField<RoleTowerPhantomAttributeInfo> phantomInfos_ = new RepeatedField<RoleTowerPhantomAttributeInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoleTowerRoleAttributeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RolePropInfo RoleProp
	{
		get
		{
			return roleProp_;
		}
		set
		{
			roleProp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleTowerPhantomAttributeInfo> PhantomInfos => phantomInfos_;

	public static RoleTowerRoleAttributeInfo Create()
	{
		return new RoleTowerRoleAttributeInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerRoleAttributeInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerRoleAttributeInfo(RoleTowerRoleAttributeInfo other)
		: this()
	{
		roleProp_ = ((other.roleProp_ != null) ? other.roleProp_.Clone() : null);
		phantomInfos_ = other.phantomInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerRoleAttributeInfo Clone()
	{
		return new RoleTowerRoleAttributeInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerRoleAttributeInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerRoleAttributeInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(RoleProp, other.RoleProp))
		{
			return false;
		}
		if (!phantomInfos_.Equals(other.phantomInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (roleProp_ != null)
		{
			num ^= RoleProp.GetHashCode();
		}
		num ^= ((object)phantomInfos_).GetHashCode();
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (roleProp_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)RoleProp);
		}
		phantomInfos_.WriteTo(ref output, _repeated_phantomInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (roleProp_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoleProp);
		}
		num += phantomInfos_.CalculateSize(_repeated_phantomInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerRoleAttributeInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.roleProp_ != null)
		{
			if (roleProp_ == null)
			{
				RoleProp = new RolePropInfo();
			}
			RoleProp.MergeFrom(other.RoleProp);
		}
		phantomInfos_.Add((IEnumerable<RoleTowerPhantomAttributeInfo>)other.phantomInfos_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 10u:
				if (roleProp_ == null)
				{
					RoleProp = new RolePropInfo();
				}
				input.ReadMessage((IMessage)(object)RoleProp);
				break;
			case 26u:
				phantomInfos_.AddEntriesFrom(ref input, _repeated_phantomInfos_codec);
				break;
			}
		}
	}
}
