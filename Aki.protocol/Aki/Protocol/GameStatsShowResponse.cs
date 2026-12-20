using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.GameStatsShowResponse)]
public sealed class GameStatsShowResponse : IMessage<GameStatsShowResponse>, IMessage, IEquatable<GameStatsShowResponse>, IDeepCloneable<GameStatsShowResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GoogleGameStatsShowFieldNumber = 10;

	private GoogleGameStatsShow googleGameStatsShow_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GoogleGameStatsShow GoogleGameStatsShow
	{
		get
		{
			return googleGameStatsShow_;
		}
		set
		{
			googleGameStatsShow_ = value;
		}
	}

	public static GameStatsShowResponse Create()
	{
		return new GameStatsShowResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameStatsShowResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameStatsShowResponse(GameStatsShowResponse other)
		: this()
	{
		googleGameStatsShow_ = ((other.googleGameStatsShow_ != null) ? other.googleGameStatsShow_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameStatsShowResponse Clone()
	{
		return new GameStatsShowResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GameStatsShowResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GameStatsShowResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(GoogleGameStatsShow, other.GoogleGameStatsShow))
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
		if (googleGameStatsShow_ != null)
		{
			num ^= GoogleGameStatsShow.GetHashCode();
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
		if (googleGameStatsShow_ != null)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)GoogleGameStatsShow);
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
		if (googleGameStatsShow_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GoogleGameStatsShow);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GameStatsShowResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.googleGameStatsShow_ != null)
		{
			if (googleGameStatsShow_ == null)
			{
				GoogleGameStatsShow = new GoogleGameStatsShow();
			}
			GoogleGameStatsShow.MergeFrom(other.GoogleGameStatsShow);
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
			if (num != 82)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (googleGameStatsShow_ == null)
			{
				GoogleGameStatsShow = new GoogleGameStatsShow();
			}
			input.ReadMessage((IMessage)(object)GoogleGameStatsShow);
		}
	}
}
