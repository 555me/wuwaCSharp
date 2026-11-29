using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleTrialCloseNotify)]
public sealed class RoleTrialCloseNotify : IMessage<RoleTrialCloseNotify>, IMessage, IEquatable<RoleTrialCloseNotify>, IDeepCloneable<RoleTrialCloseNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoleIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_roleIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> roleIds_ = new RepeatedField<int>();

	public const int EnableMapAndTeleportFieldNumber = 5;

	private bool enableMapAndTeleport_;

	public const int CanEnterDungeonListFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_canEnterDungeonList_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> canEnterDungeonList_ = new RepeatedField<int>();

	public const int ShowTipsFieldNumber = 4;

	private bool showTips_;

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

	public static RoleTrialCloseNotify Create()
	{
		return new RoleTrialCloseNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTrialCloseNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTrialCloseNotify(RoleTrialCloseNotify other)
		: this()
	{
		roleIds_ = other.roleIds_.Clone();
		enableMapAndTeleport_ = other.enableMapAndTeleport_;
		canEnterDungeonList_ = other.canEnterDungeonList_.Clone();
		showTips_ = other.showTips_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTrialCloseNotify Clone()
	{
		return new RoleTrialCloseNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTrialCloseNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTrialCloseNotify other)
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
		roleIds_.WriteTo(ref output, _repeated_roleIds_codec);
		if (ShowTips)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(ShowTips);
		}
		if (EnableMapAndTeleport)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(EnableMapAndTeleport);
		}
		canEnterDungeonList_.WriteTo(ref output, _repeated_canEnterDungeonList_codec);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTrialCloseNotify other)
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
			case 24u:
			case 26u:
				roleIds_.AddEntriesFrom(ref input, _repeated_roleIds_codec);
				break;
			case 32u:
				ShowTips = input.ReadBool();
				break;
			case 40u:
				EnableMapAndTeleport = input.ReadBool();
				break;
			case 112u:
			case 114u:
				canEnterDungeonList_.AddEntriesFrom(ref input, _repeated_canEnterDungeonList_codec);
				break;
			}
		}
	}
}
