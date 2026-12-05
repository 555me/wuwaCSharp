using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MatchChangeRoleRequest)]
public sealed class MatchChangeRoleRequest : IMessage<MatchChangeRoleRequest>, IMessage, IEquatable<MatchChangeRoleRequest>, IDeepCloneable<MatchChangeRoleRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_roleId_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> roleId_ = new RepeatedField<int>();

	public const int SkillBranchIdFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_skillBranchId_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> skillBranchId_ = new RepeatedField<int>();

	public const int TowerDefencePhantomIdFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_towerDefencePhantomId_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> towerDefencePhantomId_ = new RepeatedField<int>();

	public const int RoleContextFieldNumber = 14;

	private MatchChangeRoleContext roleContext_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RoleId => roleId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SkillBranchId => skillBranchId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> TowerDefencePhantomId => towerDefencePhantomId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchChangeRoleContext RoleContext
	{
		get
		{
			return roleContext_;
		}
		set
		{
			roleContext_ = value;
		}
	}

	public static MatchChangeRoleRequest Create()
	{
		return new MatchChangeRoleRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchChangeRoleRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchChangeRoleRequest(MatchChangeRoleRequest other)
		: this()
	{
		roleId_ = other.roleId_.Clone();
		skillBranchId_ = other.skillBranchId_.Clone();
		towerDefencePhantomId_ = other.towerDefencePhantomId_.Clone();
		roleContext_ = ((other.roleContext_ != null) ? other.roleContext_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchChangeRoleRequest Clone()
	{
		return new MatchChangeRoleRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MatchChangeRoleRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MatchChangeRoleRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!roleId_.Equals(other.roleId_))
		{
			return false;
		}
		if (!skillBranchId_.Equals(other.skillBranchId_))
		{
			return false;
		}
		if (!towerDefencePhantomId_.Equals(other.towerDefencePhantomId_))
		{
			return false;
		}
		if (!object.Equals(RoleContext, other.RoleContext))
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
		num ^= ((object)roleId_).GetHashCode();
		num ^= ((object)skillBranchId_).GetHashCode();
		num ^= ((object)towerDefencePhantomId_).GetHashCode();
		if (roleContext_ != null)
		{
			num ^= RoleContext.GetHashCode();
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
		roleId_.WriteTo(ref output, _repeated_roleId_codec);
		towerDefencePhantomId_.WriteTo(ref output, _repeated_towerDefencePhantomId_codec);
		skillBranchId_.WriteTo(ref output, _repeated_skillBranchId_codec);
		if (roleContext_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)RoleContext);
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
		num += roleId_.CalculateSize(_repeated_roleId_codec);
		num += skillBranchId_.CalculateSize(_repeated_skillBranchId_codec);
		num += towerDefencePhantomId_.CalculateSize(_repeated_towerDefencePhantomId_codec);
		if (roleContext_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoleContext);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MatchChangeRoleRequest other)
	{
		if (other == null)
		{
			return;
		}
		roleId_.Add((IEnumerable<int>)other.roleId_);
		skillBranchId_.Add((IEnumerable<int>)other.skillBranchId_);
		towerDefencePhantomId_.Add((IEnumerable<int>)other.towerDefencePhantomId_);
		if (other.roleContext_ != null)
		{
			if (roleContext_ == null)
			{
				RoleContext = new MatchChangeRoleContext();
			}
			RoleContext.MergeFrom(other.RoleContext);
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
			case 40u:
			case 42u:
				roleId_.AddEntriesFrom(ref input, _repeated_roleId_codec);
				break;
			case 80u:
			case 82u:
				towerDefencePhantomId_.AddEntriesFrom(ref input, _repeated_towerDefencePhantomId_codec);
				break;
			case 88u:
			case 90u:
				skillBranchId_.AddEntriesFrom(ref input, _repeated_skillBranchId_codec);
				break;
			case 114u:
				if (roleContext_ == null)
				{
					RoleContext = new MatchChangeRoleContext();
				}
				input.ReadMessage((IMessage)(object)RoleContext);
				break;
			}
		}
	}
}
