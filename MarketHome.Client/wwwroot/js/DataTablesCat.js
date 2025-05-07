window.DataTablesCat = {
    dataTable1: null,
    buildDataTableCat: function () {
        this.dataTable1 = $("#dtCategory").DataTable({
            "columnDefs": [{
                "targets": 0
            }],
        });
    },
    destroyDataTableCat: function () {
        if (this.dataTable1) {
            this.dataTable1.destroy();
        }
    }
}