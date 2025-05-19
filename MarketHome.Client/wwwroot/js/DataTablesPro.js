window.DataTablesPro = {
    dataTable2: null,
    buildDataTablePro: function () {
        this.dataTable2 = $("#dtProduct").DataTable({
            language: {
                url: 'https://cdn.datatables.net/plug-ins/2.3.1/i18n/es-ES.json',
            },
            columnDefs: [{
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