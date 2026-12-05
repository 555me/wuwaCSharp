using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ScenePlayerOfflineNotify)]
public sealed class ScenePlayerOfflineNotify : IMessage<ScenePlayerOfflineNotify>, IMessage, IEquatable<ScenePlayerOfflineNotify>, IDeepCloneable<ScenePlayerOfflineNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 11;

	private int playerId_;

	public const int IsOfflineFieldNumber = 10;

	private bool isOffline_;

	public const int IsReLoginFieldNumber = 15;

	private bool isReLogin_;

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
	public bool IsOffline
	{
		get
		{
			return isOffline_;
		}
		set
		{
			isOffline_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsReLogin
	{
		get
		{
			return isReLogin_;
		}
		set
		{
			isReLogin_ = value;
		}
	}

	public static ScenePlayerOfflineNotify Create()
	{
		return new ScenePlayerOfflineNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ScenePlayerOfflineNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ScenePlayerOfflineNotify(ScenePlayerOfflineNotify other)
		: this()
	{
		playerId_ = other.playerId_;
		isOffline_ = other.isOffline_;
		isReLogin_ = other.isReLogin_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ScenePlayerOfflineNotify Clone()
	{
		return new ScenePlayerOfflineNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ScenePlayerOfflineNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ScenePlayerOfflineNotify other)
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
		if (IsOffline != other.IsOffline)
		{
			return false;
		}
		if (IsReLogin != other.IsReLogin)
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
		if (IsOffline)
		{
			num ^= IsOffline.GetHashCode();
		}
		if (IsReLogin)
		{
			num ^= IsReLogin.GetHashCode();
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
		if (IsOffline)
		{
			output.WriteRawTag((byte)80);
			output.WriteBool(IsOffline);
		}
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(PlayerId);
		}
		if (IsReLogin)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(IsReLogin);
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
		if (IsOffline)
		{
			num += 2;
		}
		if (IsReLogin)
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
	public void MergeFrom(ScenePlayerOfflineNotify other)
	{
		if (other != null)
		{
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			if (other.IsOffline)
			{
				IsOffline = other.IsOffline;
			}
			if (other.IsReLogin)
			{
				IsReLogin = other.IsReLogin;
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
			case 80u:
				IsOffline = input.ReadBool();
				break;
			case 88u:
				PlayerId = input.ReadInt32();
				break;
			case 120u:
				IsReLogin = input.ReadBool();
				break;
			}
		}
	}
}
