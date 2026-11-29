using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PlayerSkillInfoPb : IMessage<PlayerSkillInfoPb>, IMessage, IEquatable<PlayerSkillInfoPb>, IDeepCloneable<PlayerSkillInfoPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoleCommonSkillInfoPbFieldNumber = 1;

	private SkillInfoPb roleCommonSkillInfoPb_;

	public const int RoleSkillInfoPbListFieldNumber = 2;

	private static readonly FieldCodec<RoleSkillInfoPb> _repeated_roleSkillInfoPbList_codec = FieldCodec.ForMessage<RoleSkillInfoPb>(18u, RoleSkillInfoPb.Parser);

	private readonly RepeatedField<RoleSkillInfoPb> roleSkillInfoPbList_ = new RepeatedField<RoleSkillInfoPb>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillInfoPb RoleCommonSkillInfoPb
	{
		get
		{
			return roleCommonSkillInfoPb_;
		}
		set
		{
			roleCommonSkillInfoPb_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleSkillInfoPb> RoleSkillInfoPbList => roleSkillInfoPbList_;

	public static PlayerSkillInfoPb Create()
	{
		return new PlayerSkillInfoPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerSkillInfoPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerSkillInfoPb(PlayerSkillInfoPb other)
		: this()
	{
		roleCommonSkillInfoPb_ = ((other.roleCommonSkillInfoPb_ != null) ? other.roleCommonSkillInfoPb_.Clone() : null);
		roleSkillInfoPbList_ = other.roleSkillInfoPbList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerSkillInfoPb Clone()
	{
		return new PlayerSkillInfoPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayerSkillInfoPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayerSkillInfoPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(RoleCommonSkillInfoPb, other.RoleCommonSkillInfoPb))
		{
			return false;
		}
		if (!roleSkillInfoPbList_.Equals(other.roleSkillInfoPbList_))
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
		if (roleCommonSkillInfoPb_ != null)
		{
			num ^= RoleCommonSkillInfoPb.GetHashCode();
		}
		num ^= ((object)roleSkillInfoPbList_).GetHashCode();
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
		if (roleCommonSkillInfoPb_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)RoleCommonSkillInfoPb);
		}
		roleSkillInfoPbList_.WriteTo(ref output, _repeated_roleSkillInfoPbList_codec);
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
		if (roleCommonSkillInfoPb_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoleCommonSkillInfoPb);
		}
		num += roleSkillInfoPbList_.CalculateSize(_repeated_roleSkillInfoPbList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlayerSkillInfoPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.roleCommonSkillInfoPb_ != null)
		{
			if (roleCommonSkillInfoPb_ == null)
			{
				RoleCommonSkillInfoPb = new SkillInfoPb();
			}
			RoleCommonSkillInfoPb.MergeFrom(other.RoleCommonSkillInfoPb);
		}
		roleSkillInfoPbList_.Add((IEnumerable<RoleSkillInfoPb>)other.roleSkillInfoPbList_);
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
				if (roleCommonSkillInfoPb_ == null)
				{
					RoleCommonSkillInfoPb = new SkillInfoPb();
				}
				input.ReadMessage((IMessage)(object)RoleCommonSkillInfoPb);
				break;
			case 18u:
				roleSkillInfoPbList_.AddEntriesFrom(ref input, _repeated_roleSkillInfoPbList_codec);
				break;
			}
		}
	}
}
