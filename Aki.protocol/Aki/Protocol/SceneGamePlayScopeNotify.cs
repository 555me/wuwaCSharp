using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SceneGamePlayScopeNotify)]
public sealed class SceneGamePlayScopeNotify : IMessage<SceneGamePlayScopeNotify>, IMessage, IEquatable<SceneGamePlayScopeNotify>, IDeepCloneable<SceneGamePlayScopeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GamePlayIdFieldNumber = 10;

	private int gamePlayId_;

	public const int IsEnterFieldNumber = 12;

	private bool isEnter_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GamePlayId
	{
		get
		{
			return gamePlayId_;
		}
		set
		{
			gamePlayId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsEnter
	{
		get
		{
			return isEnter_;
		}
		set
		{
			isEnter_ = value;
		}
	}

	public static SceneGamePlayScopeNotify Create()
	{
		return new SceneGamePlayScopeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneGamePlayScopeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneGamePlayScopeNotify(SceneGamePlayScopeNotify other)
		: this()
	{
		gamePlayId_ = other.gamePlayId_;
		isEnter_ = other.isEnter_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneGamePlayScopeNotify Clone()
	{
		return new SceneGamePlayScopeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneGamePlayScopeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneGamePlayScopeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GamePlayId != other.GamePlayId)
		{
			return false;
		}
		if (IsEnter != other.IsEnter)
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
		if (GamePlayId != 0)
		{
			num ^= GamePlayId.GetHashCode();
		}
		if (IsEnter)
		{
			num ^= IsEnter.GetHashCode();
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
		if (GamePlayId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(GamePlayId);
		}
		if (IsEnter)
		{
			output.WriteRawTag((byte)96);
			output.WriteBool(IsEnter);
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
		if (GamePlayId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GamePlayId);
		}
		if (IsEnter)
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
	public void MergeFrom(SceneGamePlayScopeNotify other)
	{
		if (other != null)
		{
			if (other.GamePlayId != 0)
			{
				GamePlayId = other.GamePlayId;
			}
			if (other.IsEnter)
			{
				IsEnter = other.IsEnter;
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
				GamePlayId = input.ReadInt32();
				break;
			case 96u:
				IsEnter = input.ReadBool();
				break;
			}
		}
	}
}
