using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PlayerDeadNotify)]
public sealed class PlayerDeadNotify : IMessage<PlayerDeadNotify>, IMessage, IEquatable<PlayerDeadNotify>, IDeepCloneable<PlayerDeadNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 5;

	private int playerId_;

	public const int DelaySecondsFieldNumber = 8;

	private int delaySeconds_;

	public const int IsAutoReviveFieldNumber = 15;

	private bool isAutoRevive_;

	public const int ReviveIdFieldNumber = 10;

	private int reviveId_;

	public const int IsLoginFieldNumber = 11;

	private bool isLogin_;

	public const int IsShowReviveFieldNumber = 2;

	private bool isShowRevive_;

	public const int ExtraDeadInfosFieldNumber = 6;

	private static readonly FieldCodec<ExtraDeadInfo> _repeated_extraDeadInfos_codec = FieldCodec.ForMessage<ExtraDeadInfo>(50u, ExtraDeadInfo.Parser);

	private readonly RepeatedField<ExtraDeadInfo> extraDeadInfos_ = new RepeatedField<ExtraDeadInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerId
	{
		get
		{
			return playerId_;
		}
		set
		{
			playerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DelaySeconds
	{
		get
		{
			return delaySeconds_;
		}
		set
		{
			delaySeconds_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsAutoRevive
	{
		get
		{
			return isAutoRevive_;
		}
		set
		{
			isAutoRevive_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ReviveId
	{
		get
		{
			return reviveId_;
		}
		set
		{
			reviveId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsLogin
	{
		get
		{
			return isLogin_;
		}
		set
		{
			isLogin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsShowRevive
	{
		get
		{
			return isShowRevive_;
		}
		set
		{
			isShowRevive_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ExtraDeadInfo> ExtraDeadInfos => extraDeadInfos_;

	public static PlayerDeadNotify Create()
	{
		return new PlayerDeadNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerDeadNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerDeadNotify(PlayerDeadNotify other)
		: this()
	{
		playerId_ = other.playerId_;
		delaySeconds_ = other.delaySeconds_;
		isAutoRevive_ = other.isAutoRevive_;
		reviveId_ = other.reviveId_;
		isLogin_ = other.isLogin_;
		isShowRevive_ = other.isShowRevive_;
		extraDeadInfos_ = other.extraDeadInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerDeadNotify Clone()
	{
		return new PlayerDeadNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayerDeadNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayerDeadNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (DelaySeconds != other.DelaySeconds)
		{
			return false;
		}
		if (IsAutoRevive != other.IsAutoRevive)
		{
			return false;
		}
		if (ReviveId != other.ReviveId)
		{
			return false;
		}
		if (IsLogin != other.IsLogin)
		{
			return false;
		}
		if (IsShowRevive != other.IsShowRevive)
		{
			return false;
		}
		if (!extraDeadInfos_.Equals(other.extraDeadInfos_))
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
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		if (DelaySeconds != 0)
		{
			num ^= DelaySeconds.GetHashCode();
		}
		if (IsAutoRevive)
		{
			num ^= IsAutoRevive.GetHashCode();
		}
		if (ReviveId != 0)
		{
			num ^= ReviveId.GetHashCode();
		}
		if (IsLogin)
		{
			num ^= IsLogin.GetHashCode();
		}
		if (IsShowRevive)
		{
			num ^= IsShowRevive.GetHashCode();
		}
		num ^= ((object)extraDeadInfos_).GetHashCode();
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
		if (IsShowRevive)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsShowRevive);
		}
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(PlayerId);
		}
		extraDeadInfos_.WriteTo(ref output, _repeated_extraDeadInfos_codec);
		if (DelaySeconds != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(DelaySeconds);
		}
		if (ReviveId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(ReviveId);
		}
		if (IsLogin)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(IsLogin);
		}
		if (IsAutoRevive)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(IsAutoRevive);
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
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		if (DelaySeconds != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DelaySeconds);
		}
		if (IsAutoRevive)
		{
			num += 2;
		}
		if (ReviveId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReviveId);
		}
		if (IsLogin)
		{
			num += 2;
		}
		if (IsShowRevive)
		{
			num += 2;
		}
		num += extraDeadInfos_.CalculateSize(_repeated_extraDeadInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlayerDeadNotify other)
	{
		if (other != null)
		{
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			if (other.DelaySeconds != 0)
			{
				DelaySeconds = other.DelaySeconds;
			}
			if (other.IsAutoRevive)
			{
				IsAutoRevive = other.IsAutoRevive;
			}
			if (other.ReviveId != 0)
			{
				ReviveId = other.ReviveId;
			}
			if (other.IsLogin)
			{
				IsLogin = other.IsLogin;
			}
			if (other.IsShowRevive)
			{
				IsShowRevive = other.IsShowRevive;
			}
			extraDeadInfos_.Add((IEnumerable<ExtraDeadInfo>)other.extraDeadInfos_);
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
			case 16u:
				IsShowRevive = input.ReadBool();
				break;
			case 40u:
				PlayerId = input.ReadInt32();
				break;
			case 50u:
				extraDeadInfos_.AddEntriesFrom(ref input, _repeated_extraDeadInfos_codec);
				break;
			case 64u:
				DelaySeconds = input.ReadInt32();
				break;
			case 80u:
				ReviveId = input.ReadInt32();
				break;
			case 88u:
				IsLogin = input.ReadBool();
				break;
			case 120u:
				IsAutoRevive = input.ReadBool();
				break;
			}
		}
	}
}
