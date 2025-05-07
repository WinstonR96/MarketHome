window.DataTablesPro = {
    dataTable2: null,
    buildDataTablePro: function () {
        this.dataTable2 = $("#dtProduct").DataTable({
            "columnDefs": [{
                "targets": 0
            }],
        });
    },
    destroyDataTablePro: function () {
        if (this.dataTable2) {
            this.dataTable2.destroy();
        }
    }
}