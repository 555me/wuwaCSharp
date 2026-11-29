using System.Collections.Generic;

public delegate void TUpdateDataListFunction<T>(List<T> dataList, bool isOutSideChange, EFilterSortType OperationType);
