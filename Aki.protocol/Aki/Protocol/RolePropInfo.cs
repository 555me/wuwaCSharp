using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RolePropInfo : IMessage<RolePropInfo>, IMessage, IEquatable<RolePropInfo>, IDeepCloneable<RolePropInfo>, IBufferMessage
{
	private static readonly MessageParser<RolePropInfo> _parser = new MessageParser<RolePropInfo>((Func<RolePropInfo>)(() => new RolePropInfo()));

	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 1;

	private int roleId_;

	public const int BasePropFieldNumber = 2;

	private static readonly FieldCodec<ArrayIntInt> _repeated_baseProp_codec = FieldCodec.ForMessage<ArrayIntInt>(18u, ArrayIntInt.Parser);

	private readonly RepeatedField<ArrayIntInt> baseProp_ = new RepeatedField<ArrayIntInt>();

	public const int AddPropFieldNumber = 3;

	private static readonly FieldCodec<ArrayIntInt> _repeated_addProp_codec = FieldCodec.ForMessage<ArrayIntInt>(26u, ArrayIntInt.Parser);

	private readonly RepeatedField<ArrayIntInt> addProp_ = new RepeatedField<ArrayIntInt>();

	public const int PhantomPropFieldNumber = 4;

	private RolePhantomPropInfo phantomProp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RolePropInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleId
	{
		get
		{
			return roleId_;
		}
		set
		{
			roleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ArrayIntInt> BaseProp => baseProp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ArrayIntInt> AddProp => addProp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RolePhantomPropInfo PhantomProp
	{
		get
		{
			return phantomProp_;
		}
		set
		{
			phantomProp_ = value;
		}
	}

	public static RolePropInfo Create()
	{
		return new RolePropInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RolePropInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RolePropInfo(RolePropInfo other)
		: this()
	{
		roleId_ = other.roleId_;
		baseProp_ = other.baseProp_.Clone();
		addProp_ = other.addProp_.Clone();
		phantomProp_ = ((other.phantomProp_ != null) ? other.phantomProp_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RolePropInfo Clone()
	{
		return new RolePropInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RolePropInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RolePropInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoleId != other.RoleId)
		{
			return false;
		}
		if (!baseProp_.Equals(other.baseProp_))
		{
			return false;
		}
		if (!addProp_.Equals(other.addProp_))
		{
			return false;
		}
		if (!object.Equals(PhantomProp, other.PhantomProp))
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
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		num ^= ((object)baseProp_).GetHashCode();
		num ^= ((object)addProp_).GetHashCode();
		if (phantomProp_ != null)
		{
			num ^= PhantomProp.GetHashCode();
		}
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
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoleId);
		}
		baseProp_.WriteTo(ref output, _repeated_baseProp_codec);
		addProp_.WriteTo(ref output, _repeated_addProp_codec);
		if (phantomProp_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)PhantomProp);
		}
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
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		num += baseProp_.CalculateSize(_repeated_baseProp_codec);
		num += addProp_.CalculateSize(_repeated_addProp_codec);
		if (phantomProp_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomProp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RolePropInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.RoleId != 0)
		{
			RoleId = other.RoleId;
		}
		baseProp_.Add((IEnumerable<ArrayIntInt>)other.baseProp_);
		addProp_.Add((IEnumerable<ArrayIntInt>)other.addProp_);
		if (other.phantomProp_ != null)
		{
			if (phantomProp_ == null)
			{
				PhantomProp = new RolePhantomPropInfo();
			}
			PhantomProp.MergeFrom(other.PhantomProp);
		}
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
			case 8u:
				RoleId = input.ReadInt32();
				break;
			case 18u:
				baseProp_.AddEntriesFrom(ref input, _repeated_baseProp_codec);
				break;
			case 26u:
				addProp_.AddEntriesFrom(ref input, _repeated_addProp_codec);
				break;
			case 34u:
				if (phantomProp_ == null)
				{
					PhantomProp = new RolePhantomPropInfo();
				}
				input.ReadMessage((IMessage)(object)PhantomProp);
				break;
			}
		}
	}
}
