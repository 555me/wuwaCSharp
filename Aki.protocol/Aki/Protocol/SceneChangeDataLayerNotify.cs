using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SceneChangeDataLayerNotify)]
public sealed class SceneChangeDataLayerNotify : IMessage<SceneChangeDataLayerNotify>, IMessage, IEquatable<SceneChangeDataLayerNotify>, IDeepCloneable<SceneChangeDataLayerNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LoadDataLayersFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_loadDataLayers_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> loadDataLayers_ = new RepeatedField<int>();

	public const int UnloadDataLayersFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_unloadDataLayers_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> unloadDataLayers_ = new RepeatedField<int>();

	public const int SequencePathFieldNumber = 1;

	private string sequencePath_ = "";

	public const int MaterialDataForLoadedLayersFieldNumber = 7;

	private string materialDataForLoadedLayers_ = "";

	public const int MaterialDataForUnloadLayersFieldNumber = 2;

	private string materialDataForUnloadLayers_ = "";

	public const int EntityIdFieldNumber = 8;

	private int entityId_;

	public const int SeqMarkBeforeModifyMatFieldNumber = 10;

	private string seqMarkBeforeModifyMat_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> LoadDataLayers => loadDataLayers_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnloadDataLayers => unloadDataLayers_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string SequencePath
	{
		get
		{
			return sequencePath_;
		}
		set
		{
			sequencePath_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string MaterialDataForLoadedLayers
	{
		get
		{
			return materialDataForLoadedLayers_;
		}
		set
		{
			materialDataForLoadedLayers_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string MaterialDataForUnloadLayers
	{
		get
		{
			return materialDataForUnloadLayers_;
		}
		set
		{
			materialDataForUnloadLayers_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EntityId
	{
		get
		{
			return entityId_;
		}
		set
		{
			entityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string SeqMarkBeforeModifyMat
	{
		get
		{
			return seqMarkBeforeModifyMat_;
		}
		set
		{
			seqMarkBeforeModifyMat_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static SceneChangeDataLayerNotify Create()
	{
		return new SceneChangeDataLayerNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneChangeDataLayerNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneChangeDataLayerNotify(SceneChangeDataLayerNotify other)
		: this()
	{
		loadDataLayers_ = other.loadDataLayers_.Clone();
		unloadDataLayers_ = other.unloadDataLayers_.Clone();
		sequencePath_ = other.sequencePath_;
		materialDataForLoadedLayers_ = other.materialDataForLoadedLayers_;
		materialDataForUnloadLayers_ = other.materialDataForUnloadLayers_;
		entityId_ = other.entityId_;
		seqMarkBeforeModifyMat_ = other.seqMarkBeforeModifyMat_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneChangeDataLayerNotify Clone()
	{
		return new SceneChangeDataLayerNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneChangeDataLayerNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneChangeDataLayerNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!loadDataLayers_.Equals(other.loadDataLayers_))
		{
			return false;
		}
		if (!unloadDataLayers_.Equals(other.unloadDataLayers_))
		{
			return false;
		}
		if (SequencePath != other.SequencePath)
		{
			return false;
		}
		if (MaterialDataForLoadedLayers != other.MaterialDataForLoadedLayers)
		{
			return false;
		}
		if (MaterialDataForUnloadLayers != other.MaterialDataForUnloadLayers)
		{
			return false;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (SeqMarkBeforeModifyMat != other.SeqMarkBeforeModifyMat)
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
		num ^= ((object)loadDataLayers_).GetHashCode();
		num ^= ((object)unloadDataLayers_).GetHashCode();
		if (SequencePath.Length != 0)
		{
			num ^= SequencePath.GetHashCode();
		}
		if (MaterialDataForLoadedLayers.Length != 0)
		{
			num ^= MaterialDataForLoadedLayers.GetHashCode();
		}
		if (MaterialDataForUnloadLayers.Length != 0)
		{
			num ^= MaterialDataForUnloadLayers.GetHashCode();
		}
		if (EntityId != 0)
		{
			num ^= EntityId.GetHashCode();
		}
		if (SeqMarkBeforeModifyMat.Length != 0)
		{
			num ^= SeqMarkBeforeModifyMat.GetHashCode();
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
		if (SequencePath.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(SequencePath);
		}
		if (MaterialDataForUnloadLayers.Length != 0)
		{
			output.WriteRawTag((byte)18);
			output.WriteString(MaterialDataForUnloadLayers);
		}
		unloadDataLayers_.WriteTo(ref output, _repeated_unloadDataLayers_codec);
		if (MaterialDataForLoadedLayers.Length != 0)
		{
			output.WriteRawTag((byte)58);
			output.WriteString(MaterialDataForLoadedLayers);
		}
		if (EntityId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(EntityId);
		}
		if (SeqMarkBeforeModifyMat.Length != 0)
		{
			output.WriteRawTag((byte)82);
			output.WriteString(SeqMarkBeforeModifyMat);
		}
		loadDataLayers_.WriteTo(ref output, _repeated_loadDataLayers_codec);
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
		num += loadDataLayers_.CalculateSize(_repeated_loadDataLayers_codec);
		num += unloadDataLayers_.CalculateSize(_repeated_unloadDataLayers_codec);
		if (SequencePath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SequencePath);
		}
		if (MaterialDataForLoadedLayers.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MaterialDataForLoadedLayers);
		}
		if (MaterialDataForUnloadLayers.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MaterialDataForUnloadLayers);
		}
		if (EntityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntityId);
		}
		if (SeqMarkBeforeModifyMat.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SeqMarkBeforeModifyMat);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneChangeDataLayerNotify other)
	{
		if (other != null)
		{
			loadDataLayers_.Add((IEnumerable<int>)other.loadDataLayers_);
			unloadDataLayers_.Add((IEnumerable<int>)other.unloadDataLayers_);
			if (other.SequencePath.Length != 0)
			{
				SequencePath = other.SequencePath;
			}
			if (other.MaterialDataForLoadedLayers.Length != 0)
			{
				MaterialDataForLoadedLayers = other.MaterialDataForLoadedLayers;
			}
			if (other.MaterialDataForUnloadLayers.Length != 0)
			{
				MaterialDataForUnloadLayers = other.MaterialDataForUnloadLayers;
			}
			if (other.EntityId != 0)
			{
				EntityId = other.EntityId;
			}
			if (other.SeqMarkBeforeModifyMat.Length != 0)
			{
				SeqMarkBeforeModifyMat = other.SeqMarkBeforeModifyMat;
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
			case 10u:
				SequencePath = input.ReadString();
				break;
			case 18u:
				MaterialDataForUnloadLayers = input.ReadString();
				break;
			case 40u:
			case 42u:
				unloadDataLayers_.AddEntriesFrom(ref input, _repeated_unloadDataLayers_codec);
				break;
			case 58u:
				MaterialDataForLoadedLayers = input.ReadString();
				break;
			case 64u:
				EntityId = input.ReadInt32();
				break;
			case 82u:
				SeqMarkBeforeModifyMat = input.ReadString();
				break;
			case 120u:
			case 122u:
				loadDataLayers_.AddEntriesFrom(ref input, _repeated_loadDataLayers_codec);
				break;
			}
		}
	}
}
