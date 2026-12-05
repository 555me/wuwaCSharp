using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleBuffUnlockView : IMessage<RoleBuffUnlockView>, IMessage, IEquatable<RoleBuffUnlockView>, IDeepCloneable<RoleBuffUnlockView>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RogueResRoleFieldNumber = 1;

	private RogueResRole rogueResRole_;

	public const int BuffsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_buffs_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> buffs_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResRole RogueResRole
	{
		get
		{
			return rogueResRole_;
		}
		set
		{
			rogueResRole_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Buffs => buffs_;

	public static RoleBuffUnlockView Create()
	{
		return new RoleBuffUnlockView();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleBuffUnlockView()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleBuffUnlockView(RoleBuffUnlockView other)
		: this()
	{
		rogueResRole_ = ((other.rogueResRole_ != null) ? other.rogueResRole_.Clone() : null);
		buffs_ = other.buffs_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleBuffUnlockView Clone()
	{
		return new RoleBuffUnlockView(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleBuffUnlockView);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleBuffUnlockView other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(RogueResRole, other.RogueResRole))
		{
			return false;
		}
		if (!buffs_.Equals(other.buffs_))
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
		if (rogueResRole_ != null)
		{
			num ^= RogueResRole.GetHashCode();
		}
		num ^= ((object)buffs_).GetHashCode();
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
		if (rogueResRole_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)RogueResRole);
		}
		buffs_.WriteTo(ref output, _repeated_buffs_codec);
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
		if (rogueResRole_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueResRole);
		}
		num += buffs_.CalculateSize(_repeated_buffs_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleBuffUnlockView other)
	{
		if (other == null)
		{
			return;
		}
		if (other.rogueResRole_ != null)
		{
			if (rogueResRole_ == null)
			{
				RogueResRole = new RogueResRole();
			}
			RogueResRole.MergeFrom(other.RogueResRole);
		}
		buffs_.Add((IEnumerable<int>)other.buffs_);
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
				if (rogueResRole_ == null)
				{
					RogueResRole = new RogueResRole();
				}
				input.ReadMessage((IMessage)(object)RogueResRole);
				break;
			case 16u:
			case 18u:
				buffs_.AddEntriesFrom(ref input, _repeated_buffs_codec);
				break;
			}
		}
	}
}
