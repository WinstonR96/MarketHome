window.DataTablesLog = {
    dataTable3: null,
    buildDataTablesLog: function () {
        this.dataTable3 = $(".dtLogMarmet").DataTable({
            "columnDefs": [{
                "targets": 0
            }],
        });
    },
    destroyDataTablesLog: function () {
        if (this.dataTable3) {
            this.dataTable3.destroy();
        }
    }
}
