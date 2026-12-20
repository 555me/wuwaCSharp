using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MapMarkRequest)]
public sealed class MapMarkRequest : IMessage<MapMarkRequest>, IMessage, IEquatable<MapMarkRequest>, IDeepCloneable<MapMarkRequest>, IBufferMessage
{
	public enum ParamsOneofCase
	{
		None = 0,
		TemporaryTeleportParam = 14,
		TreasureBoxParam = 15
	}

	private UnknownFieldSet _unknownFields;

	public const int MarkPointRequestInfoFieldNumber = 6;

	private MarkPointRequestInfo markPointRequestInfo_;

	public const int TemporaryTeleportParamFieldNumber = 14;

	public const int TreasureBoxParamFieldNumber = 15;

	private object params_;

	private ParamsOneofCase paramsCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MarkPointRequestInfo MarkPointRequestInfo
	{
		get
		{
			return markPointRequestInfo_;
		}
		set
		{
			markPointRequestInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TemporaryTeleportParam TemporaryTeleportParam
	{
		get
		{
			if (paramsCase_ != ParamsOneofCase.TemporaryTeleportParam)
			{
				return null;
			}
			return (TemporaryTeleportParam)params_;
		}
		set
		{
			params_ = value;
			paramsCase_ = ((value != null) ? ParamsOneofCase.TemporaryTeleportParam : ParamsOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TreasureBoxParam TreasureBoxParam
	{
		get
		{
			if (paramsCase_ != ParamsOneofCase.TreasureBoxParam)
			{
				return null;
			}
			return (TreasureBoxParam)params_;
		}
		set
		{
			params_ = value;
			paramsCase_ = ((value != null) ? ParamsOneofCase.TreasureBoxParam : ParamsOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ParamsOneofCase ParamsCase => paramsCase_;

	public static MapMarkRequest Create()
	{
		return new MapMarkRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapMarkRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapMarkRequest(MapMarkRequest other)
		: this()
	{
		markPointRequestInfo_ = ((other.markPointRequestInfo_ != null) ? other.markPointRequestInfo_.Clone() : null);
		switch (other.ParamsCase)
		{
		case ParamsOneofCase.TemporaryTeleportParam:
			TemporaryTeleportParam = other.TemporaryTeleportParam.Clone();
			break;
		case ParamsOneofCase.TreasureBoxParam:
			TreasureBoxParam = other.TreasureBoxParam.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapMarkRequest Clone()
	{
		return new MapMarkRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearParams()
	{
		paramsCase_ = ParamsOneofCase.None;
		params_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MapMarkRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MapMarkRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(MarkPointRequestInfo, other.MarkPointRequestInfo))
		{
			return false;
		}
		if (!object.Equals(TemporaryTeleportParam, other.TemporaryTeleportParam))
		{
			return false;
		}
		if (!object.Equals(TreasureBoxParam, other.TreasureBoxParam))
		{
			return false;
		}
		if (ParamsCase != other.ParamsCase)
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
		if (markPointRequestInfo_ != null)
		{
			num ^= MarkPointRequestInfo.GetHashCode();
		}
		if (paramsCase_ == ParamsOneofCase.TemporaryTeleportParam)
		{
			num ^= TemporaryTeleportParam.GetHashCode();
		}
		if (paramsCase_ == ParamsOneofCase.TreasureBoxParam)
		{
			num ^= TreasureBoxParam.GetHashCode();
		}
		num ^= (int)paramsCase_;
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
		if (markPointRequestInfo_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)MarkPointRequestInfo);
		}
		if (paramsCase_ == ParamsOneofCase.TemporaryTeleportParam)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)TemporaryTeleportParam);
		}
		if (paramsCase_ == ParamsOneofCase.TreasureBoxParam)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)TreasureBoxParam);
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
		if (markPointRequestInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MarkPointRequestInfo);
		}
		if (paramsCase_ == ParamsOneofCase.TemporaryTeleportParam)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TemporaryTeleportParam);
		}
		if (paramsCase_ == ParamsOneofCase.TreasureBoxParam)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TreasureBoxParam);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MapMarkRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.markPointRequestInfo_ != null)
		{
			if (markPointRequestInfo_ == null)
			{
				MarkPointRequestInfo = new MarkPointRequestInfo();
			}
			MarkPointRequestInfo.MergeFrom(other.MarkPointRequestInfo);
		}
		switch (other.ParamsCase)
		{
		case ParamsOneofCase.TemporaryTeleportParam:
			if (TemporaryTeleportParam == null)
			{
				TemporaryTeleportParam = new TemporaryTeleportParam();
			}
			TemporaryTeleportParam.MergeFrom(other.TemporaryTeleportParam);
			break;
		case ParamsOneofCase.TreasureBoxParam:
			if (TreasureBoxParam == null)
			{
				TreasureBoxParam = new TreasureBoxParam();
			}
			TreasureBoxParam.MergeFrom(other.TreasureBoxParam);
			break;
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
			case 50u:
				if (markPointRequestInfo_ == null)
				{
					MarkPointRequestInfo = new MarkPointRequestInfo();
				}
				input.ReadMessage((IMessage)(object)MarkPointRequestInfo);
				break;
			case 114u:
			{
				TemporaryTeleportParam temporaryTeleportParam = new TemporaryTeleportParam();
				if (paramsCase_ == ParamsOneofCase.TemporaryTeleportParam)
				{
					temporaryTeleportParam.MergeFrom(TemporaryTeleportParam);
				}
				input.ReadMessage((IMessage)(object)temporaryTeleportParam);
				TemporaryTeleportParam = temporaryTeleportParam;
				break;
			}
			case 122u:
			{
				TreasureBoxParam treasureBoxParam = new TreasureBoxParam();
				if (paramsCase_ == ParamsOneofCase.TreasureBoxParam)
				{
					treasureBoxParam.MergeFrom(TreasureBoxParam);
				}
				input.ReadMessage((IMessage)(object)treasureBoxParam);
				TreasureBoxParam = treasureBoxParam;
				break;
			}
			}
		}
	}
}
