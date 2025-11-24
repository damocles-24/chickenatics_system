Public Interface IManageStockItems
    Sub LoadIngredients(Optional searchText As String = "")
    Sub RecalculateProductStock()
End Interface
