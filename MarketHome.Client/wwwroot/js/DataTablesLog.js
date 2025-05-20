window.DataTablesLog = {
    dataTable3: null,
    buildDataTablesLog: function () {
        this.dataTable3 = $("#dtLogMarmet").DataTable({
            language: {
                url: 'https://cdn.datatables.net/plug-ins/2.3.1/i18n/es-ES.json',
            },
            columnDefs: [{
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
