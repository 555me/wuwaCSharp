using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleTrialOpenNotify)]
public sealed class RoleTrialOpenNotify : IMessage<RoleTrialOpenNotify>, IMessage, IEquatable<RoleTrialOpenNotify>, IDeepCloneable<RoleTrialOpenNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoleIdsFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_roleIds_codec = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> roleIds_ = new RepeatedField<int>();

	public const int EnableMapAndTeleportFieldNumber = 11;

	private bool enableMapAndTeleport_;

	public const int CanEnterDungeonListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_canEnterDungeonList_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> canEnterDungeonList_ = new RepeatedField<int>();

	public const int ShowTipsFieldNumber = 7;

	private bool showTips_;

	public const int TrialRoleItemsFieldNumber = 14;

	private static readonly FieldCodec<TrialRoleItem> _repeated_trialRoleItems_codec = FieldCodec.ForMessage<TrialRoleItem>(114u, TrialRoleItem.Parser);

	private readonly RepeatedField<TrialRoleItem> trialRoleItems_ = new RepeatedField<TrialRoleItem>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RoleIds => roleIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool EnableMapAndTeleport
	{
		get
		{
			return enableMapAndTeleport_;
		}
		set
		{
			enableMapAndTeleport_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> CanEnterDungeonList => canEnterDungeonList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ShowTips
	{
		get
		{
			return showTips_;
		}
		set
		{
			showTips_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TrialRoleItem> TrialRoleItems => trialRoleItems_;

	public static RoleTrialOpenNotify Create()
	{
		return new RoleTrialOpenNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTrialOpenNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTrialOpenNotify(RoleTrialOpenNotify other)
		: this()
	{
		roleIds_ = other.roleIds_.Clone();
		enableMapAndTeleport_ = other.enableMapAndTeleport_;
		canEnterDungeonList_ = other.canEnterDungeonList_.Clone();
		showTips_ = other.showTips_;
		trialRoleItems_ = other.trialRoleItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTrialOpenNotify Clone()
	{
		return new RoleTrialOpenNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTrialOpenNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTrialOpenNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!roleIds_.Equals(other.roleIds_))
		{
			return false;
		}
		if (EnableMapAndTeleport != other.EnableMapAndTeleport)
		{
			return false;
		}
		if (!canEnterDungeonList_.Equals(other.canEnterDungeonList_))
		{
			return false;
		}
		if (ShowTips != other.ShowTips)
		{
			return false;
		}
		if (!trialRoleItems_.Equals(other.trialRoleItems_))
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
		num ^= ((object)roleIds_).GetHashCode();
		if (EnableMapAndTeleport)
		{
			num ^= EnableMapAndTeleport.GetHashCode();
		}
		num ^= ((object)canEnterDungeonList_).GetHashCode();
		if (ShowTips)
		{
			num ^= ShowTips.GetHashCode();
		}
		num ^= ((object)trialRoleItems_).GetHashCode();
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
		canEnterDungeonList_.WriteTo(ref output, _repeated_canEnterDungeonList_codec);
		if (ShowTips)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(ShowTips);
		}
		if (EnableMapAndTeleport)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(EnableMapAndTeleport);
		}
		roleIds_.WriteTo(ref output, _repeated_roleIds_codec);
		trialRoleItems_.WriteTo(ref output, _repeated_trialRoleItems_codec);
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
		num += roleIds_.CalculateSize(_repeated_roleIds_codec);
		if (EnableMapAndTeleport)
		{
			num += 2;
		}
		num += canEnterDungeonList_.CalculateSize(_repeated_canEnterDungeonList_codec);
		if (ShowTips)
		{
			num += 2;
		}
		num += trialRoleItems_.CalculateSize(_repeated_trialRoleItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTrialOpenNotify other)
	{
		if (other != null)
		{
			roleIds_.Add((IEnumerable<int>)other.roleIds_);
			if (other.EnableMapAndTeleport)
			{
				EnableMapAndTeleport = other.EnableMapAndTeleport;
			}
			canEnterDungeonList_.Add((IEnumerable<int>)other.canEnterDungeonList_);
			if (other.ShowTips)
			{
				ShowTips = other.ShowTips;
			}
			trialRoleItems_.Add((IEnumerable<TrialRoleItem>)other.trialRoleItems_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
				canEnterDungeonList_.AddEntriesFrom(ref input, _repeated_canEnterDungeonList_codec);
				break;
			case 56u:
				ShowTips = input.ReadBool();
				break;
			case 88u:
				EnableMapAndTeleport = input.ReadBool();
				break;
			case 96u:
			case 98u:
				roleIds_.AddEntriesFrom(ref input, _repeated_roleIds_codec);
				break;
			case 114u:
				trialRoleItems_.AddEntriesFrom(ref input, _repeated_trialRoleItems_codec);
				break;
			}
		}
	}
}
