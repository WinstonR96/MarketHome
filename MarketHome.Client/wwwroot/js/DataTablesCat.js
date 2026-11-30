window.DataTablesCat = {
    dataTable1: null,
    buildDataTableCat: function () {
        this.dataTable1 = $("#dtCategory").DataTable({
            language: {
                url: 'https://cdn.datatables.net/plug-ins/2.3.1/i18n/es-ES.json',
            },
            columnDefs: [{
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