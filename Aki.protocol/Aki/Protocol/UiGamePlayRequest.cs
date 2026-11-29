using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.UiGamePlayRequest)]
public sealed class UiGamePlayRequest : IMessage<UiGamePlayRequest>, IMessage, IEquatable<UiGamePlayRequest>, IDeepCloneable<UiGamePlayRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 4;

	private UiGamePlayType type_;

	public const int GamePlayKeyFieldNumber = 14;

	private string gamePlayKey_ = "";

	public const int GamePlayDataFieldNumber = 13;

	private UiGamePlayData gamePlayData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UiGamePlayType Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string GamePlayKey
	{
		get
		{
			return gamePlayKey_;
		}
		set
		{
			gamePlayKey_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UiGamePlayData GamePlayData
	{
		get
		{
			return gamePlayData_;
		}
		set
		{
			gamePlayData_ = value;
		}
	}

	public static UiGamePlayRequest Create()
	{
		return new UiGamePlayRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UiGamePlayRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UiGamePlayRequest(UiGamePlayRequest other)
		: this()
	{
		type_ = other.type_;
		gamePlayKey_ = other.gamePlayKey_;
		gamePlayData_ = ((other.gamePlayData_ != null) ? other.gamePlayData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UiGamePlayRequest Clone()
	{
		return new UiGamePlayRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as UiGamePlayRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(UiGamePlayRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (GamePlayKey != other.GamePlayKey)
		{
			return false;
		}
		if (!object.Equals(GamePlayData, other.GamePlayData))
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
		if (Type != UiGamePlayType.Cipher)
		{
			num ^= Type.GetHashCode();
		}
		if (GamePlayKey.Length != 0)
		{
			num ^= GamePlayKey.GetHashCode();
		}
		if (gamePlayData_ != null)
		{
			num ^= GamePlayData.GetHashCode();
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
		if (Type != UiGamePlayType.Cipher)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)Type);
		}
		if (gamePlayData_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)GamePlayData);
		}
		if (GamePlayKey.Length != 0)
		{
			output.WriteRawTag((byte)114);
			output.WriteString(GamePlayKey);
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
		if (Type != UiGamePlayType.Cipher)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (GamePlayKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GamePlayKey);
		}
		if (gamePlayData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GamePlayData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(UiGamePlayRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Type != UiGamePlayType.Cipher)
		{
			Type = other.Type;
		}
		if (other.GamePlayKey.Length != 0)
		{
			GamePlayKey = other.GamePlayKey;
		}
		if (other.gamePlayData_ != null)
		{
			if (gamePlayData_ == null)
			{
				GamePlayData = new UiGamePlayData();
			}
			GamePlayData.MergeFrom(other.GamePlayData);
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
			case 32u:
				Type = (UiGamePlayType)input.ReadEnum();
				break;
			case 106u:
				if (gamePlayData_ == null)
				{
					GamePlayData = new UiGamePlayData();
				}
				input.ReadMessage((IMessage)(object)GamePlayData);
				break;
			case 114u:
				GamePlayKey = input.ReadString();
				break;
			}
		}
	}
}
